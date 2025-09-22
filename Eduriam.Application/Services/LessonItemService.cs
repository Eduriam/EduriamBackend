using AutoMapper;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services;

public class LessonItemService : ILessonItemService
{
    private readonly ILessonItemRepository _lessonItemRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;
    private readonly LearningOptions _configuration;

    public LessonItemService(ILessonItemRepository lessonItemRepository, ILessonRepository lessonRepository, ICourseRepository courseRepository, AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration)
    {
        _lessonItemRepository = lessonItemRepository;
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
        _dbContext = dbContext;
        _mapper = mapper;
        _configuration = configuration.Value;
    }

    public CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel)
    {
        var item = _mapper.Map<LessonItem>(createItemModel);
        _lessonItemRepository.AddItem(item);
        _dbContext.SaveChanges();
        return _mapper.Map<CreateItemRespModel>(item);
    }

    public async Task AddLessonItem(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        var lesson = await _lessonRepository.GetById(lessonId);
        if (lesson != null)
        {
            var item = await _lessonItemRepository.GetById(lessonItemId);
            if (item != null)
            {
                if (item.Type == lesson.Type)
                    await _lessonRepository.AddLessonItemWithOrder(lesson.Id, item, itemModel.OrderInLesson);
                else throw new LessonTypeMismatchException();
            }
            else throw new InvalidIdException("Lesson item does not exist.");
            var users = await _lessonRepository.GetUsers(lessonId);
            foreach (var user in users)
            {
                await _lessonItemRepository.AddToUser(lessonItemId, user);
            }

            _dbContext.SaveChanges();
        }
        else throw new InvalidIdException("Lesson does not exist.");
    }

    public async Task AddWordToCustom(int courseId, int lessonId, int wordId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetForUser(lessonId);
            if (lesson.CourseId == courseId)
            {
                if (lesson.IsCustom)
                {
                    var item = await _lessonItemRepository.GetWordById(wordId);
                    if (item != null)
                    {
                        if (await _lessonRepository.AddLessonItem(lessonId, item))
                        {
                            var userItem = await _lessonItemRepository.GetUserLessonItem(item.Id);
                            var userLesson = await _lessonRepository.GetUserLesson(lesson.Id);
                            if (userItem != null && userItem.ItemState == LessonItemState.Review)
                            {
                                userLesson.ItemsDone++;

                            }
                            if (userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                            {
                                userLesson.IsLearned = true;
                            }
                            else
                                userLesson.IsLearned = false;
                        }
                        
                    }
                    else throw new InvalidIdException("Word does not exist.");
                    var users = await _lessonRepository.GetUsers(lessonId);
                    foreach (var user in users)
                    {
                        await _lessonItemRepository.AddToUser(wordId, user);
                    }

                    _dbContext.SaveChanges();
                }
                else throw new AccessDeniedException("You have not created this lesson.");
            }
            else throw new InvalidIdException("No such lesson in this course.");

        }
        else throw new UserNotInCourseException();
    }

    public async Task RemoveWordFromCustom(int courseId, int lessonId, int wordId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetForUser(lessonId);
            if (lesson.CourseId == courseId)
            {
                if (lesson.IsCustom)
                {
                    var item = await _lessonItemRepository.GetWordById(wordId);
                    if (item != null)
                    {
                        if(await _lessonRepository.RemoveWord(lessonId, item)){
                            var userItem = await _lessonItemRepository.GetUserLessonItem(item.Id);
                            var userLesson = await _lessonRepository.GetUserLesson(lesson.Id);
                            if (userItem != null && userItem.ItemState == LessonItemState.Review)
                            {
                                userLesson.ItemsDone--;
                            }
                            else if(userItem != null && userItem.ItemState == LessonItemState.New)
                            {
                                if (userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                                {
                                    userLesson.IsLearned = true;
                                }

                            }
                        }

                    }
                    else throw new InvalidIdException("Word does not exist.");

                    _dbContext.SaveChanges();
                }
                else throw new AccessDeniedException("You have not created this lesson.");
            }
            else throw new InvalidIdException("No such lesson in this course.");
        }
        else throw new UserNotInCourseException();

    }

    public CreateWordRespModel CreateWord(CreateWordModel createWordModel)
    {
        var word = _mapper.Map<Word>(createWordModel);
        _lessonItemRepository.AddWord(word);
        _dbContext.SaveChanges();
        return _mapper.Map<CreateWordRespModel>(word);

    }

    public async Task<IEnumerable<GetWordBriefModel>> GetVocabularyInCourse(int courseId, VocabularyFilter filter)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var vocab = await _lessonItemRepository.GetVocabularyInCourse(courseId, filter);
            return _mapper.Map<List<GetWordBriefModel>>(vocab);
        }
        throw new UserNotInCourseException();
    }

    public async Task<GetWordModel> GetWordDetails(int courseId, int wordId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var word = await _lessonItemRepository.GetWordWithExamples(wordId);
            if (word != null)
            {
                if (await _lessonItemRepository.WordInCourse(wordId, courseId))
                {
                    var wordModel = _mapper.Map<GetWordModel>(word);

                    if (await _lessonItemRepository.IsFavorite(wordId))
                        wordModel.Favorite = true;

                    var userLessonItem = await _lessonItemRepository.GetUserLessonItem(wordId);
                    wordModel.LearningState = userLessonItem.ItemState;
                    if (userLessonItem.ItemState == LessonItemState.Review)
                    {
                        wordModel.DateToReview = userLessonItem.DateToReview.Value.Date;
                    }
                    
                    return wordModel;
                }
                else throw new InvalidIdException("No such word in this course.");
            }
            else throw new InvalidIdException("Word does not exist.");
        }
        else throw new UserNotInCourseException();
    }

    public async Task ModifyWordStatus(int courseId, int wordId, LessonItemStatusModel lessonItemStatusModel)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var word = await _lessonItemRepository.GetWordById(wordId);
            if (word != null)
            {
                if (await _lessonItemRepository.WordInCourse(wordId, courseId))
                {
                    var userLessonItem = await _lessonItemRepository.GetUserLessonItem(wordId);
                    if (lessonItemStatusModel.Favorite != null)
                    {
                        userLessonItem.IsFavorite = lessonItemStatusModel.Favorite.Value;
                    }
                    if (lessonItemStatusModel.MarkAsLearned == true)
                    {

                        userLessonItem.Easiness = _configuration.BoostEasiness;
                        userLessonItem.Interval = _configuration.BoostInterval;
                        userLessonItem.Repetitions = _configuration.BoostRepetitions;
                        userLessonItem.DateToReview = DateTime.Today.AddDays(userLessonItem.Interval);
                        userLessonItem.ItemState = LessonItemState.Review;

                        if (userLessonItem.ItemState == LessonItemState.New)
                        {
                            var userLessons = await _lessonItemRepository.GetUserLessons(wordId);
                            foreach (var userLesson in userLessons)
                            {
                                if (++userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                                {
                                    userLesson.IsLearned = true;
                                }
                            }
                        }
                    }
                    _dbContext.SaveChanges();
                }
                else throw new InvalidIdException("No such word in this course.");
            }
            else throw new InvalidIdException("Word does not exist.");
        }
        else throw new UserNotInCourseException();
    }
}
