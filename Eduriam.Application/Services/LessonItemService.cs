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

public class LessonItemService(ILessonItemRepository lessonItemRepository, ILessonRepository lessonRepository, 
    ICourseRepository courseRepository, AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration) : ILessonItemService
{
    private readonly LearningOptions _configuration = configuration.Value;

    public CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel)
    {
        var item = mapper.Map<LessonItem>(createItemModel);
        lessonItemRepository.AddItem(item);
        dbContext.SaveChanges();
        return mapper.Map<CreateItemRespModel>(item);
    }

    public async Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        var lesson = await lessonRepository.GetByIdAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        var item = await lessonItemRepository.GetByIdAsync(lessonItemId) 
            ?? throw new InvalidIdException("Lesson item does not exist.");

        if (item.Type != lesson.Type)
            throw new LessonTypeMismatchException();

        await lessonRepository.AddLessonItemWithOrderAsync(lesson.Id, item, itemModel.OrderInLesson);

        var users = await lessonRepository.GetUsersAsync(lessonId);
        foreach (var user in users)
        {
            await lessonItemRepository.AddToUserAsync(lessonItemId, user);
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task AddWordToCustomAsync(int courseId, int lessonId, int wordId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUserAsync(lessonId);
        
        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        if (!lesson.IsCustom)
            throw new AccessDeniedException("You have not created this lesson.");

        var item = await lessonItemRepository.GetWordByIdAsync(wordId) 
            ?? throw new InvalidIdException("Word does not exist.");

        if (await lessonRepository.AddLessonItemAsync(lessonId, item))
        {
            var userItem = await lessonItemRepository.GetUserLessonItemAsync(item.Id);
            var userLesson = await lessonRepository.GetUserLessonAsync(lesson.Id);
            
            if (userItem?.ItemState == LessonItemState.Review)
            {
                userLesson.ItemsDone++;
            }

            userLesson.IsLearned = userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal;
        }

        var users = await lessonRepository.GetUsersAsync(lessonId);
        foreach (var user in users)
        {
            await lessonItemRepository.AddToUserAsync(wordId, user);
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveWordFromCustomAsync(int courseId, int lessonId, int wordId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetForUserAsync(lessonId);
        
        if (lesson.CourseId != courseId)
            throw new InvalidIdException("No such lesson in this course.");

        if (!lesson.IsCustom)
            throw new AccessDeniedException("You have not created this lesson.");

        var item = await lessonItemRepository.GetWordByIdAsync(wordId) 
            ?? throw new InvalidIdException("Word does not exist.");

        if (await lessonRepository.RemoveWordAsync(lessonId, item))
        {
            var userItem = await lessonItemRepository.GetUserLessonItemAsync(item.Id);
            var userLesson = await lessonRepository.GetUserLessonAsync(lesson.Id);
            
            if (userItem?.ItemState == LessonItemState.Review)
            {
                userLesson.ItemsDone--;
            }
            else if (userItem?.ItemState == LessonItemState.New)
            {
                userLesson.IsLearned = userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal;
            }
        }

        await dbContext.SaveChangesAsync();
    }

    public CreateWordRespModel CreateWord(CreateWordModel createWordModel)
    {
        var word = mapper.Map<Word>(createWordModel);
        lessonItemRepository.AddWord(word);
        dbContext.SaveChanges();
        return mapper.Map<CreateWordRespModel>(word);
    }

    public async Task<IEnumerable<GetWordBriefModel>> GetVocabularyInCourseAsync(int courseId, VocabularyFilter filter)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var vocab = await lessonItemRepository.GetVocabularyInCourseAsync(courseId, filter);
        return mapper.Map<List<GetWordBriefModel>>(vocab);
    }

    public async Task<GetWordModel> GetWordDetailsAsync(int courseId, int wordId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var word = await lessonItemRepository.GetWordWithExamplesAsync(wordId) 
            ?? throw new InvalidIdException("Word does not exist.");

        if (!await lessonItemRepository.WordInCourseAsync(wordId, courseId))
            throw new InvalidIdException("No such word in this course.");

        var wordModel = mapper.Map<GetWordModel>(word);

        if (await lessonItemRepository.IsFavoriteAsync(wordId))
            wordModel.Favorite = true;

        var userLessonItem = await lessonItemRepository.GetUserLessonItemAsync(wordId);
        wordModel.LearningState = userLessonItem.ItemState;
        
        if (userLessonItem.ItemState == LessonItemState.Review)
        {
            wordModel.DateToReview = userLessonItem.DateToReview?.Date;
        }

        return wordModel;
    }

    public async Task ModifyWordStatusAsync(int courseId, int wordId, LessonItemStatusModel lessonItemStatusModel)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var word = await lessonItemRepository.GetWordByIdAsync(wordId) 
            ?? throw new InvalidIdException("Word does not exist.");

        if (!await lessonItemRepository.WordInCourseAsync(wordId, courseId))
            throw new InvalidIdException("No such word in this course.");

        var userLessonItem = await lessonItemRepository.GetUserLessonItemAsync(wordId);
        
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
                var userLessons = await lessonItemRepository.GetUserLessonsAsync(wordId);
                foreach (var userLesson in userLessons)
                {
                    if (++userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                    {
                        userLesson.IsLearned = true;
                    }
                }
            }
        }
        
        await dbContext.SaveChangesAsync();
    }
}
