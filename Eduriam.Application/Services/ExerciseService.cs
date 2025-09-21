using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.LearningSteps;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Unit;

namespace Eduriam.Application.Services;

public class ExerciseService : IExerciseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ExerciseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<LearningStep> CreateLearningStep(CreateLearningStepModel createLearningStepModel, long lessonItemId)
    {
        var lessonItem = await _unitOfWork.LessonItemRepository.GetById(lessonItemId);
        if (lessonItem != null)
        {
            var learningStep = _mapper.Map<LearningStep>(createLearningStepModel);
            _unitOfWork.LearningStepRepository.Add(learningStep);
            learningStep.LessonItem = lessonItem;
            _unitOfWork.SaveChanges();
            foreach (var exerciseModel in createLearningStepModel.ExercisesId)
            {
                var exercise = await _unitOfWork.ExerciseRepository.GetById(exerciseModel.Id);
                if (exercise != null)
                {
                    if (exercise.LessonItemId == lessonItemId)
                    {
                        await _unitOfWork.LearningStepRepository.AddExercise(learningStep.Id, exercise);
                    }
                    else throw new LessonItemMismatchException(null);
                }
                else throw new InvalidIDException("Exercise " + exerciseModel.Id + " does not exist.");
            }
            _unitOfWork.SaveChanges();
            return learningStep;
        }
        else throw new InvalidIDException("Lesson item does not exist.");
    }

    public async Task<Exercise> CreateExercise(CreateExerciseModel exerciseModel, long lessonItemId)
    {
        var lessonItem = await _unitOfWork.LessonItemRepository.GetById(lessonItemId);
        if (lessonItem != null)
        {
            var exercise = _mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
            _unitOfWork.ExerciseRepository.AddExercise(exercise);
            exercise.LessonItem = lessonItem;
            _unitOfWork.SaveChanges();
            return exercise;
        }
        else throw new InvalidIDException("Lesson item does not exist.");
    }

}
