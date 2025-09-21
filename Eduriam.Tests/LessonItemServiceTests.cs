using AutoMapper;
using Eduriam.Application.Config;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;
using Eduriam.Data.Unit;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework.Internal;

namespace Eduriam.Tests;

public class LessonItemServiceTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void GetVocabularyInCourse_NotInCourse()
    {

        var mockCourseRepo = new Mock<ICourseRepository>();
        mockCourseRepo.Setup(m => m.IsEnrolled(It.IsAny<long>()).Result).Returns(false);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.CourseRepository).Returns(mockCourseRepo.Object);

        var mockMapper = new Mock<IMapper>();
        var mockOptions = Options.Create(new LearningSettings());

        var lis = new LessonItemService(mockUnitOfWork.Object, mockMapper.Object, mockOptions);

        Assert.ThrowsAsync<UserNotInCourseException>(async () => await lis.GetVocabularyInCourse(1, new VocabularyFilter()));
    }

    [Test]
    public void GetVocabularyInCourse()
    {
        List<Word> vocab = [new Word { Id = 1, NameL1 = "a", NameL2 = "b" }, new Word { Id = 2, NameL1 = "c", NameL2 = "d" }, new Word { Id = 3, NameL1 = "e", NameL2 = "f" }];
        List<GetWordBriefModel> vocabModels = [new GetWordBriefModel { Id = 1, NameL1 = "a", NameL2 = "b" }, new GetWordBriefModel { Id = 2, NameL1 = "c", NameL2 = "d" }, new GetWordBriefModel { Id = 3, NameL1 = "e", NameL2 = "f" }];

        var mockCourseRepo = new Mock<ICourseRepository>();
        mockCourseRepo.Setup(m => m.IsEnrolled(It.IsAny<long>()).Result).Returns(true);

        var mockLessonItemRepo = new Mock<ILessonItemRepository>();
        mockLessonItemRepo.Setup(m => m.GetVocabularyInCourse(It.IsAny<long>(), It.IsAny<VocabularyFilter>()).Result).Returns(vocab);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.CourseRepository).Returns(mockCourseRepo.Object);
        mockUnitOfWork.Setup(m => m.LessonItemRepository).Returns(mockLessonItemRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<List<GetWordBriefModel>>(vocab)).Returns(vocabModels);

        var mockOptions = Options.Create(new LearningSettings());

        var lis = new LessonItemService(mockUnitOfWork.Object, mockMapper.Object, mockOptions);

        Assert.That(lis.GetVocabularyInCourse(1, new VocabularyFilter()).Result, Is.EquivalentTo(vocabModels));
    }

    [Test]
    public void GetWordDetails_Invalid()
    {

        var mockCourseRepo = new Mock<ICourseRepository>();
        mockCourseRepo.Setup(m => m.IsEnrolled(It.IsAny<long>()).Result).Returns(true);

        var mockLessonItemRepo = new Mock<ILessonItemRepository>();
        mockLessonItemRepo.Setup(m => m.GetWordById(It.IsAny<long>()).Result).Returns<ILessonItemRepository, Word?>(null);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.CourseRepository).Returns(mockCourseRepo.Object);
        mockUnitOfWork.Setup(m => m.LessonItemRepository).Returns(mockLessonItemRepo.Object);

        var mockMapper = new Mock<IMapper>();
        var mockOptions = Options.Create(new LearningSettings());

        var lis = new LessonItemService(mockUnitOfWork.Object, mockMapper.Object, mockOptions);

        Assert.ThrowsAsync<InvalidIDException>(async () => await lis.GetWordDetails(1, 1));
    }

    [Test]
    public void GetWordDetails_NotInCourse()
    {
        var word = new Word { Id = 1, NameL1 = "a", NameL2 = "b" };

        var mockCourseRepo = new Mock<ICourseRepository>();
        mockCourseRepo.Setup(m => m.IsEnrolled(It.IsAny<long>()).Result).Returns(true);

        var mockLessonItemRepo = new Mock<ILessonItemRepository>();
        mockLessonItemRepo.Setup(m => m.GetWordById(It.IsAny<long>()).Result).Returns(word);
        mockLessonItemRepo.Setup(m => m.WordInCourse(It.IsAny<long>(), It.IsAny<long>()).Result).Returns(false);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.CourseRepository).Returns(mockCourseRepo.Object);
        mockUnitOfWork.Setup(m => m.LessonItemRepository).Returns(mockLessonItemRepo.Object);

        var mockMapper = new Mock<IMapper>();
        var mockOptions = Options.Create(new LearningSettings());

        var lis = new LessonItemService(mockUnitOfWork.Object, mockMapper.Object, mockOptions);

        Assert.ThrowsAsync<InvalidIDException>(async () => await lis.GetWordDetails(1, 1));
    }

    [Test]
    public void GetWordDetails()
    {
        var word = new Word { Id = 1, NameL1 = "a", NameL2 = "b" };
        var userLessonItem = new UserLessonItem { Id = 1, UserId = "abc", LessonItemId = 1, ItemState = LessonItemState.REVIEW, DateToReview = new DateTime(2024, 1, 1)};

        var wordModel = new GetWordModel { Id = 1, NameL1 = "a", NameL2 = "b" };
        var resWordModel = new GetWordModel { Id = 1, NameL1 = "a", NameL2 = "b", Favorite = true, LearningState = LessonItemState.REVIEW, DateToReview = new DateTime(2024, 1, 1) };

        var mockCourseRepo = new Mock<ICourseRepository>();
        mockCourseRepo.Setup(m => m.IsEnrolled(It.IsAny<long>()).Result).Returns(true);

        var mockLessonItemRepo = new Mock<ILessonItemRepository>();
        mockLessonItemRepo.Setup(m => m.GetWordWithExamples(It.IsAny<long>()).Result).Returns(word);
        mockLessonItemRepo.Setup(m => m.WordInCourse(It.IsAny<long>(), It.IsAny<long>()).Result).Returns(true);
        mockLessonItemRepo.Setup(m => m.IsFavorite(It.IsAny<long>())).Returns(true);
        mockLessonItemRepo.Setup(m => m.GetUserLessonItem(It.IsAny<long>()).Result).Returns(userLessonItem);

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.CourseRepository).Returns(mockCourseRepo.Object);
        mockUnitOfWork.Setup(m => m.LessonItemRepository).Returns(mockLessonItemRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetWordModel>(word)).Returns(wordModel);

        var mockOptions = Options.Create(new LearningSettings());

        var lis = new LessonItemService(mockUnitOfWork.Object, mockMapper.Object, mockOptions);

        var res = lis.GetWordDetails(1, 1).Result;
        
        Assert.That(res.Id, Is.EqualTo(resWordModel.Id));
        Assert.That(res.NameL1, Is.EqualTo(resWordModel.NameL1));
        Assert.That(res.NameL2, Is.EqualTo(resWordModel.NameL2));
        Assert.That(res.Favorite, Is.EqualTo(resWordModel.Favorite));
        Assert.That(res.LearningState, Is.EqualTo(resWordModel.LearningState));
        Assert.That(res.DateToReview, Is.EqualTo(resWordModel.DateToReview));
    }
}