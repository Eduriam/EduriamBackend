using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class ExerciseService(IExerciseRepository exerciseRepository, ILessonItemRepository lessonItemRepository, AppDbContenxt dbContext,
    IMapper mapper) : IExerciseService
{
    public async Task<Exercise> CreateExerciseAsync(CreateExerciseModel exerciseModel, int lessonItemId)
    {
        var lessonItem = await lessonItemRepository.GetByIdAsync(lessonItemId)
            ?? throw new InvalidIdException("Lesson item does not exist.");

        var exercise = mapper.Map<CreateExerciseModel, Exercise>(exerciseModel);
        exerciseRepository.AddExercise(exercise);
        exercise.LessonItem = lessonItem;
        await dbContext.SaveChangesAsync();

        return exercise;
    }
}
