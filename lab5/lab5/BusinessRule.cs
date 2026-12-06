using System;
using System.Reflection;

namespace lab5
{
    public abstract class BusinessRule
    {
        public string Property { get; set; }
        public string Error { get; set; }

        protected BusinessRule(string property, string error)
        {
            Property = property;
            Error = error;
        }

        public abstract bool Validate(BusinessObject businessObject);

        protected object? GetPropertyValue(BusinessObject businessObject)
        {
            PropertyInfo? prop = businessObject.GetType().GetProperty(Property);
            return prop?.GetValue(businessObject, null);
        }
    }

    public sealed class RequiredStringRule : BusinessRule
    {
        public RequiredStringRule(string property, string error) : base(property, error) { }

        public override bool Validate(BusinessObject businessObject) =>
            GetPropertyValue(businessObject) is string value && !string.IsNullOrWhiteSpace(value);
    }

    public sealed class NonNegativeDoubleRule : BusinessRule
    {
        public NonNegativeDoubleRule(string property, string error) : base(property, error) { }

        public override bool Validate(BusinessObject businessObject) =>
            GetPropertyValue(businessObject) is double d &&
            !double.IsNaN(d) &&
            !double.IsInfinity(d) &&
            d >= 0;
    }
}