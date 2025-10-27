using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services.Contracts;

public interface IExerciseService
{
    Task<Exercise> CreateExerciseAsync(CreateExerciseModel exerciseModel, int lessonItemId);
}