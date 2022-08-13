namespace MES.Application.Library.Messages
{
    public static class ErrorMessage
    {
        public static readonly string ItemNotFound = "The Item Not Found";
        public static readonly string ItemNotFoundWithItemName = "The {0} Not Found";
        public static readonly string SelectAnItem = "Please Selecte At Least One {0}";
        public static readonly string ItemDuplicate = "{0} Is Duplicate";

        public static readonly string FunctionHasNoRoute = "The selected function has no route";
        public static readonly string ConnectionStringIsNotValid = "Connection string is not valid";

        public static readonly string PleaseEnterTheTitle = "Please enter the title";
        public static readonly string PleaseEnterValidDateAndTime = "Please enter valid date and time";
        public static readonly string RecursStepMustBeAPositiveNumberAndGreaterThanZero = "Recurs step must be a positive number and greater than zero";
        public static readonly string TheDailyOccursTimeMustBeAPositiveNumberAndGreaterThanZero = "The daily occurs time must be a positive number and greater than zero";
        public static readonly string TheDayOfTheMonthMustBeBetweenOneAndTwelve = "The day of the month must be between 1 and 12";
        public static readonly string TheDailyStartTimeMustBeSmallerThanDailyEndTime = "The Daily start time must be smaller than daily end time";
        public static readonly string TheStartDateMustBeSmallerThanEndDate = "The start date must be smaller than end date";
        public static readonly string TitleIsDuplicate = "Title is duplicate.";

        public static readonly string ThereIsNoChangesDetected = "There is no changes detected";
        public static readonly string ReloadPageDueToUserChanges = "Please refresh the page. Suspicious changes have been detected.";
    }
}
