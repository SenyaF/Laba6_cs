namespace BusinessObjects
{
    public class BusinessRule
    {
        public string PropertyName { get; }
        public string ErrorMessage { get; }

        public BusinessRule(string propertyName, string errorMessage)
        {
            PropertyName = propertyName;
            ErrorMessage = errorMessage;
        }
    }
}
