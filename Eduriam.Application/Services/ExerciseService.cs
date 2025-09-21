using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class ExerciseService : IExerciseService
{
    private readonly IExerciseRepository _exerciseRepository;
    private readonly ILessonItemRepository _lessonItemRepository;
    private readonly ILearningStepRepository _learningStepRepository;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;

    public ExerciseService(IExerciseRepository exerciseRepository, ILessonItemRepository lessonItemRepository, ILearningStepRepository learningStepRepository, AppDbContenxt dbContext, IMapper mapper)
    {
        _exerciseRepository = exerciseRepository;
        _lessonItemRepository = lessonItemRepository;
        _learningStepRepository = learningStepRepository;
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<LearningStep> CreateLearningStep(CreateLearningStepModel createLearningStepModel, int lessonItemId)
    {
        var lessonItem = await _lessonItemRepository.GetById(lessonItemId);
        if (lessonItem != null)
        {
            var learningStep = _mapper.Map<LearningStep>(createLearningStepModel);
            _learningStepRepository.Add(learningStep);
            learningStep.LessonItem = lessonItem;
            _dbContext.SaveChanges();
            foreach (var exerciseModel in createLearningStepModel.ExercisesId)
            {
                var exercise = await _exerciseRepository.GetById(exerciseModel.Id);
                if (exercise != null)
                {
                    if (exercise.LessonItemId == lessonItemId)
                    {
                        await _learningStepRepository.AddExercise(learningStep.Id, exercise);
                    }
                    else throw new LessonItemMismatchException(null);
                }
                else throw new InvalidIDException("Exercise " + exerciseModel.Id + " does not exist.");
            }
            _dbContext.SaveChanges();
            return learningStep;
        }
        else throw new InvalidIDException("Lesson item does not exist.");
    }

    public async Task<Exercise> CreateExercise(CreateExerciseModel exerciseModel, int lessonItemId)
    {
        var lessonItem = await _lessonItemRepository.GetById(lessonItemId);
        if (lessonItem != null)
        {
            var exercise = _mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
            _exerciseRepository.AddExercise(exercise);
            exercise.LessonItem = lessonItem;
            _dbContext.SaveChanges();
            return exercise;
        }
        else throw new InvalidIDException("Lesson item does not exist.");
    }

}
