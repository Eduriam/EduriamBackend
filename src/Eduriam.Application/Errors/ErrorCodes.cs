namespace Eduriam.Application.Errors;

public static class ErrorCodes
{
    // Keep codes grouped by domain and preserve string values for API compatibility.
    public static class Common
    {
        public const string InternalServerError = "INTERNAL_SERVER_ERROR";
        public const string ValidationFailed = "VALIDATION_FAILED";
        public const string Forbidden = "FORBIDDEN";
    }

    public static class Auth
    {
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string WrongEmailOrPassword = "WRONG_EMAIL_OR_PASSWORD";
        public const string WrongEmail = "WRONG_EMAIL";
        public const string EmailNotConfirmed = "EMAIL_NOT_CONFIRMED";
        public const string EmailConfirmationTokenExpired = "EMAIL_CONFIRMATION_TOKEN_EXPIRED";
        public const string UserNotAuthenticated = "USER_NOT_AUTHENTICATED";
        public const string InvalidRefreshToken = "INVALID_REFRESH_TOKEN";
        public const string InvalidClientCredentials = "INVALID_CLIENT_CREDENTIALS";
        public const string ClientCredentialsExpired = "CLIENT_CREDENTIALS_EXPIRED";
        public const string UserNameTaken = "USERNAME_TAKEN";
        public const string EmailAddressTaken = "EMAIL_ADDRESS_TAKEN";
        public const string PasswordTooShort = "PASSWORD_TOO_SHORT";
        public const string InvalidEmailAddress = "INVALID_EMAIL_ADDRESS";
        public const string InvalidUserName = "INVALID_USERNAME";
        public const string InvalidOrExpiredState = "INVALID_OR_EXPIRED_STATE";
        public const string InvalidOrExpiredAuthCode = "INVALID_OR_EXPIRED_AUTH_CODE";
        public const string GoogleTokenExchangeFailed = "GOOGLE_TOKEN_EXCHANGE_FAILED";
        public const string InvalidGoogleToken = "INVALID_GOOGLE_TOKEN";
        public const string GoogleAccountAlreadyLinked = "GOOGLE_ACCOUNT_ALREADY_LINKED";
        public const string FailedToGenerateUniqueUsername = "FAILED_TO_GENERATE_UNIQUE_USERNAME";
    }

    public static class Courses
    {
        public const string CourseNotFound = "COURSE_NOT_FOUND";
        public const string StudyPathNotFound = "STUDY_PATH_NOT_FOUND";
        public const string ProductNotFound = "PRODUCT_NOT_FOUND";
        public const string LessonNotFound = "LESSON_NOT_FOUND";
        public const string ChapterNotFound = "CHAPTER_NOT_FOUND";
        public const string SectionNotFound = "SECTION_NOT_FOUND";
        public const string EnrollmentNotFound = "ENROLLMENT_NOT_FOUND";
        public const string CertificateNotFound = "CERTIFICATE_NOT_FOUND";
        public const string NoAtomsInLesson = "NO_ATOMS_IN_LESSON";
        public const string LessonIdOrCourseIdRequired = "LESSON_ID_OR_COURSE_ID_REQUIRED";
        public const string UserNotEnrolledInCourse = "USER_NOT_ENROLLED_IN_COURSE";
        public const string AllLessonsCompleted = "ALL_LESSONS_COMPLETED";
        public const string CourseNotRegisteredForUser = "COURSE_NOT_REGISTERED_FOR_USER";
        public const string NoSuchLessonInCourse = "NO_SUCH_LESSON_IN_COURSE";
        public const string LessonDeleteHasDependencies = "LESSON_DELETE_HAS_DEPENDENCIES";
        public const string CourseDeleteHasDependencies = "COURSE_DELETE_HAS_DEPENDENCIES";
        public const string AtomDeleteHasDependencies = "ATOM_DELETE_HAS_DEPENDENCIES";
        public const string ChapterDeleteHasDependencies = "CHAPTER_DELETE_HAS_DEPENDENCIES";
        public const string SectionDeleteHasDependencies = "SECTION_DELETE_HAS_DEPENDENCIES";
    }

    public static class StudySessions
    {
        public const string StudyBlockNotFound = "STUDY_BLOCK_NOT_FOUND";
        public const string InvalidStudySessionMode = "INVALID_STUDY_SESSION_MODE";
        public const string StudySessionNotFoundOrExpired = "STUDY_SESSION_NOT_FOUND_OR_EXPIRED";
        public const string StudySessionForbidden = "STUDY_SESSION_FORBIDDEN";
        public const string NoChestsConfigured = "NO_CHESTS_CONFIGURED";
        public const string UserChestNotFound = "USER_CHEST_NOT_FOUND";
        public const string ChestAlreadyOpened = "CHEST_ALREADY_OPENED";
        public const string ChestMustBeOpenedBeforeDoubling = "CHEST_MUST_BE_OPENED_BEFORE_DOUBLING";
        public const string ChestRewardAlreadyDoubled = "CHEST_REWARD_ALREADY_DOUBLED";
        public const string InsufficientEnergy = "INSUFFICIENT_ENERGY";
    }

    public static class Atoms
    {
        public const string AtomNotFound = "ATOM_NOT_FOUND";
    }

    public static class Users
    {
        public const string CannotFollowYourself = "CANNOT_FOLLOW_YOURSELF";
        public const string UsernameTaken = "USERNAME_TAKEN";
    }

    public static class Subscriptions
    {
        public const string SubscriptionInProgress = "SUBSCRIPTION_IN_PROGRESS";
        public const string TrialNotEligible = "TRIAL_NOT_ELIGIBLE";
        public const string NoActiveSubscription = "NO_ACTIVE_SUBSCRIPTION";
        public const string UnknownSubscriptionId = "UNKNOWN_SUBSCRIPTION_ID";
        public const string SubscriptionCreateFailed = "SUBSCRIPTION_CREATE_FAILED";
        public const string SubscriptionLoadTrialingFailed = "SUBSCRIPTION_LOAD_TRIALING_FAILED";
        public const string SubscriptionLoadTrialedFailed = "SUBSCRIPTION_LOAD_TRIALED_FAILED";
        public const string SubscriptionResumeFailed = "SUBSCRIPTION_RESUME_FAILED";
        public const string StripeWebhookInvalid = "STRIPE_WEBHOOK_INVALID";
    }

    public static class Shop
    {
        public const string ShopItemNotFound = "SHOP_ITEM_NOT_FOUND";
        public const string InsufficientBalance = "INSUFFICIENT_BALANCE";
        public const string ShopItemNotUnlocked = "SHOP_ITEM_NOT_UNLOCKED";
        public const string PurchaseLimitReached = "PURCHASE_LIMIT_REACHED";
        public const string UserShopItemNotFound = "USER_SHOP_ITEM_NOT_FOUND";
        public const string StreakFreezeAlreadyConsumed = "STREAK_FREEZE_ALREADY_CONSUMED";
        public const string AchievementNotFound = "ACHIEVEMENT_NOT_FOUND";
        public const string ShopItemInvalidImage = "SHOP_ITEM_INVALID_IMAGE";
        public const string ShopConsumeWrongItemType = "SHOP_CONSUME_WRONG_ITEM_TYPE";
    }

    public static class Feed
    {
        public const string FeedItemNotFound = "FEED_ITEM_NOT_FOUND";
        public const string FeedItemForbidden = "FEED_ITEM_FORBIDDEN";
        public const string FeedReactionInvalid = "FEED_REACTION_INVALID";
        public const string FeedReactionNotFound = "FEED_REACTION_NOT_FOUND";
    }
}

