using AutoMapper;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;
using Eduriam.Data.Unit;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework.Internal;

namespace Eduriam.Tests;

public class UserServiceTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void GetFollowing()
    {
        var user1 = new User();
        user1.Id = "abc"; user1.Name = "Pepa"; user1.UserName = "pepik123";
        var user2 = new User();
        user2.Id = "abcde"; user2.Name = "Karel"; user2.UserName = "kaja1234";
        var users = new List<User> { user1, user2 };

        GetFollowerModel user1Model = new();
        user1Model.Id = "abc"; user1Model.Name = "Pepa"; user1Model.Username = "pepik123"; user1Model.IsFollowed = true;
        GetFollowerModel user2Model = new();
        user2Model.Id = "abcde"; user2Model.Name = "Karel"; user2Model.Username = "kaja1234"; user2Model.IsFollowed = false;
        var userModels = new List<GetFollowerModel> { user1Model, user2Model };

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetFollowing(It.IsAny<string>()).Result).Returns(users);
        mockUserRepo.Setup(m => m.IsFollowed(user1.Id).Result).Returns(true);
        mockUserRepo.Setup(m => m.IsFollowed(user2.Id).Result).Returns(false);

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<List<GetFollowerModel>>(users)).Returns(userModels);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        Assert.That(us.GetFollowing("x").Result, Is.EquivalentTo(userModels));
    }

    [Test]
    public void GetFollowers()
    {
        var user1 = new User();
        user1.Id = "abc"; user1.Name = "Pepa"; user1.UserName = "pepik123";
        var user2 = new User();
        user2.Id = "abcde"; user2.Name = "Karel"; user2.UserName = "kaja1234";
        var users = new List<User> { user1, user2 };

        GetFollowerModel user1Model = new();
        user1Model.Id = "abc"; user1Model.Name = "Pepa"; user1Model.Username = "pepik123"; user1Model.IsFollowed = true;
        GetFollowerModel user2Model = new();
        user2Model.Id = "abcde"; user2Model.Name = "Karel"; user2Model.Username = "kaja1234"; user2Model.IsFollowed = false;
        var userModels = new List<GetFollowerModel> { user1Model, user2Model };

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetFollowers(It.IsAny<string>()).Result).Returns(users);
        mockUserRepo.Setup(m => m.IsFollowed(user1.Id).Result).Returns(true);
        mockUserRepo.Setup(m => m.IsFollowed(user2.Id).Result).Returns(false);

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<List<GetFollowerModel>>(users)).Returns(userModels);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        Assert.That(us.GetFollowers("x").Result, Is.EquivalentTo(userModels));
    }

    [Test]
    public void ChangeSettings_Empty()
    {
        var user = new User();
        user.Id = "abc"; user.Name = "Pepa"; user.UserName = "pepik123"; user.Email = "pepa@okurka.com"; user.DailyGoalMs = 10000;

        ChangeUserSettingsModel changeUserSettingsModel = new();

        var getUserSettingsModel = new GetUserSettingsModel();
        getUserSettingsModel.Name = "Pepa"; getUserSettingsModel.Username = "pepik123"; getUserSettingsModel.Email = "pepa@okurka.com"; getUserSettingsModel.DailyGoal = 10000;

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetCurrentUser()).Returns(user);

        var mockUserManager = MockUserManager(new List<User> { user });

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);
        mockUnitOfWork.Setup(m => m.UserManager).Returns(mockUserManager.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetUserSettingsModel>(user)).Returns(getUserSettingsModel);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        var result = us.ChangeSettings(changeUserSettingsModel);
        Assert.That(result.Name, Is.EqualTo(getUserSettingsModel.Name));
        Assert.That(result.Username, Is.EqualTo(getUserSettingsModel.Username));
        Assert.That(result.Email, Is.EqualTo(getUserSettingsModel.Email));
    }

    [Test]
    public void ChangeSettings_Username()
    {
        var user = new User();
        user.Id = "abc"; user.Name = "Pepa"; user.UserName = "pepik123"; user.Email = "pepa@okurka.com"; user.DailyGoalMs = 10000;

        ChangeUserSettingsModel changeUserSettingsModel = new();
        changeUserSettingsModel.Username = "pepicek";

        var getUserSettingsModel = new GetUserSettingsModel();
        getUserSettingsModel.Name = "Pepa"; getUserSettingsModel.Username = "pepicek"; getUserSettingsModel.Email = "pepa@okurka.com"; getUserSettingsModel.DailyGoal = 10000;

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetCurrentUser()).Returns(user);

        var mockUserManager = MockUserManager(new List<User> { user });

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);
        mockUnitOfWork.Setup(m => m.UserManager).Returns(mockUserManager.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetUserSettingsModel>(user)).Returns(getUserSettingsModel);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        var result = us.ChangeSettings(changeUserSettingsModel);
        Assert.That(result.Username, Is.EqualTo("pepicek"));
    }

    [Test]
    public void ChangeSettings_Username_Dailygoal()
    {
        var user = new User();
        user.Id = "abc"; user.Name = "Pepa"; user.UserName = "pepik123"; user.Email = "pepa@okurka.com"; user.DailyGoalMs = 10000;

        ChangeUserSettingsModel changeUserSettingsModel = new();
        changeUserSettingsModel.Username = "pepicek";
        changeUserSettingsModel.DailyGoal = 500;

        var getUserSettingsModel = new GetUserSettingsModel();
        getUserSettingsModel.Name = "Pepa"; getUserSettingsModel.Username = "pepicek"; getUserSettingsModel.Email = "pepa@okurka.com"; getUserSettingsModel.DailyGoal = 500;

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetCurrentUser()).Returns(user);

        var mockUserManager = MockUserManager(new List<User> { user });

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);
        mockUnitOfWork.Setup(m => m.UserManager).Returns(mockUserManager.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetUserSettingsModel>(user)).Returns(getUserSettingsModel);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        var result = us.ChangeSettings(changeUserSettingsModel);
        Assert.That(result.Username, Is.EqualTo("pepicek"));
        Assert.That(result.DailyGoal, Is.EqualTo(500));
    }

    [Test]
    public void GetSettings()
    {
        var user = new User();
        user.Id = "abc"; user.Name = "Pepa"; user.UserName = "pepik123"; user.Email = "pepa@okurka.com"; user.DailyGoalMs = 10000;


        var getUserSettingsModel = new GetUserSettingsModel();
        getUserSettingsModel.Name = "Pepa"; getUserSettingsModel.Username = "pepik123"; getUserSettingsModel.Email = "pepa@okurka.com"; getUserSettingsModel.DailyGoal = 10000;

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetCurrentUser()).Returns(user);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetUserSettingsModel>(user)).Returns(getUserSettingsModel);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        var result = us.GetSettings();
        Assert.That(result.Name, Is.EqualTo(getUserSettingsModel.Name));
        Assert.That(result.Username, Is.EqualTo(getUserSettingsModel.Username));
        Assert.That(result.Email, Is.EqualTo(getUserSettingsModel.Email));
    }

    [Test]
    public void GetUsers()
    {
        var user1 = new User();
        user1.Id = "abc"; user1.Name = "Pepa"; user1.UserName = "pepik123"; user1.ProfileImageUrl = "url";
        var user2 = new User();
        user2.Id = "abcde"; user2.Name = "Karel"; user2.UserName = "kaja1234"; user2.ProfileImageUrl = "url";
        var users = new List<User> { user1, user2 };

        GetUserBriefModel user1Model = new();
        user1Model.Id = "abc"; user1Model.Name = "Pepa"; user1Model.Username = "pepik123"; user1Model.ProfileImageUrl = "url";
        GetUserBriefModel user2Model = new();
        user2Model.Id = "abcde"; user2Model.Name = "Karel"; user2Model.Username = "kaja1234"; user2Model.ProfileImageUrl = "url";
        var userModels = new List<GetUserBriefModel> { user1Model, user2Model };

        GetUserBriefModel user1ModelRes = new();
        user1ModelRes.Id = "abc"; user1ModelRes.Name = "Pepa"; user1ModelRes.Username = "pepik123"; user1ModelRes.ProfileImageUrl = "url"; user1ModelRes.IsFollowed = true;
        GetUserBriefModel user2ModelRes = new();
        user2ModelRes.Id = "abcde"; user2ModelRes.Name = "Karel"; user2ModelRes.Username = "kaja1234"; user2ModelRes.ProfileImageUrl = "url"; user2ModelRes.IsFollowed = false;
        var usersModelRes = new List<GetUserBriefModel> { user1ModelRes, user2ModelRes };

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetUsers(It.IsAny<UserFilter>()).Result).Returns(users);
        mockUserRepo.Setup(m => m.IsFollowed(user1.Id).Result).Returns(true);
        mockUserRepo.Setup(m => m.IsFollowed(user2.Id).Result).Returns(false);

        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<List<GetUserBriefModel>>(users)).Returns(userModels);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);
        var res = us.GetUsers(new UserFilter()).Result;
        
        Assert.That(res.ElementAt(0).Id, Is.EqualTo(usersModelRes[0].Id));
        Assert.That(res.ElementAt(0).Name, Is.EqualTo(usersModelRes[0].Name));
        Assert.That(res.ElementAt(0).Username, Is.EqualTo(usersModelRes[0].Username));
        Assert.That(res.ElementAt(0).ProfileImageUrl, Is.EqualTo(usersModelRes[0].ProfileImageUrl));
        Assert.That(res.ElementAt(0).IsFollowed, Is.EqualTo(usersModelRes[0].IsFollowed));

        Assert.That(res.ElementAt(1).Id, Is.EqualTo(usersModelRes[1].Id));
        Assert.That(res.ElementAt(1).Name, Is.EqualTo(usersModelRes[1].Name));
        Assert.That(res.ElementAt(1).Username, Is.EqualTo(usersModelRes[1].Username));
        Assert.That(res.ElementAt(1).ProfileImageUrl, Is.EqualTo(usersModelRes[1].ProfileImageUrl));
        Assert.That(res.ElementAt(1).IsFollowed, Is.EqualTo(usersModelRes[1].IsFollowed));
    }

    [Test]
    public void GetUserPublicData()
    {
        var user = new User();
        user.Id = "abc"; user.Name = "Pepa"; user.UserName = "pepik123"; user.Email = "pepa@okurka.com"; user.DailyGoalMs = 10000;
        user.Followers = [new User { Id = "def" }, new User { Id = "ghi" }];
        user.Following = [new User { Id = "ghi" }];


        var getUserPublicModel = new GetUserPublicModel();
        getUserPublicModel.Id = "abc"; getUserPublicModel.Name = "Pepa"; getUserPublicModel.Username = "pepik123";

        var resultModel = new GetUserPublicModel();
        resultModel.Id = "abc"; resultModel.Name = "Pepa"; resultModel.Username = "pepik123"; resultModel.IsFollowed = true; resultModel.Following = 1; resultModel.Followers = 2;

        var mockUserRepo = new Mock<IUserRepository>();
        mockUserRepo.Setup(m => m.GetUserWithStatsAndFollowers("abc").Result).Returns(user);
        mockUserRepo.Setup(m => m.IsFollowed("abc").Result).Returns(true);


        var mockUnitOfWork = new Mock<IUnitOfWork>();
        mockUnitOfWork.Setup(m => m.UserRepository).Returns(mockUserRepo.Object);

        var mockMapper = new Mock<IMapper>();
        mockMapper.Setup(m => m.Map<GetUserPublicModel>(user)).Returns(getUserPublicModel);

        var us = new UserService(mockUnitOfWork.Object, mockMapper.Object);

        var res = us.GetUserPublicData("abc").Result;
        
        Assert.That(res.Id, Is.EqualTo(resultModel.Id));
        Assert.That(res.Name, Is.EqualTo(resultModel.Name));
        Assert.That(res.Username, Is.EqualTo(resultModel.Username));
        Assert.That(res.IsFollowed, Is.EqualTo(resultModel.IsFollowed));
        Assert.That(res.Following, Is.EqualTo(resultModel.Following));
        Assert.That(res.Followers, Is.EqualTo(resultModel.Followers));
    }

    public static Mock<UserManager<TUser>> MockUserManager<TUser>(List<TUser> ls) where TUser : class
    {
        var store = new Mock<IUserStore<TUser>>();
        var mgr = new Mock<UserManager<TUser>>(store.Object, null, null, null, null, null, null, null, null);
        mgr.Object.UserValidators.Add(new UserValidator<TUser>());
        mgr.Object.PasswordValidators.Add(new PasswordValidator<TUser>());

        return mgr;
    }
}