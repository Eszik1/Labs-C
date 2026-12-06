using System.Collections.Generic;
using System.Xml.Serialization;

namespace lab5
{
    public abstract class BusinessObject
    {
        private readonly List<BusinessRule> _rules = new();
        private readonly List<string> _errors = new();

        [XmlIgnore]
        public IReadOnlyList<string> Errors => _errors;

        protected void AddRule(BusinessRule rule)
        {
            _rules.Add(rule);
        }

        public virtual bool IsValid()
        {
            _errors.Clear();
            foreach (BusinessRule rule in _rules)
            {
                if (!rule.Validate(this))
                {
                    _errors.Add($"{rule.Property}: {rule.Error}");
                }
            }
            return _errors.Count == 0;
        }
    }
}