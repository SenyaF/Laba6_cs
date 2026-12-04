using System.Collections.Generic;
using System.Linq;

namespace BusinessObjects
{
    public abstract class BusinessObject
    {
        private readonly List<BusinessRule> _rules = new List<BusinessRule>();

        public IReadOnlyList<BusinessRule> BrokenRules => _rules.AsReadOnly();

        protected void AddRule(BusinessRule rule) => _rules.Add(rule);

        protected void ClearRules() => _rules.Clear();

        protected abstract void Validate();

        public bool IsValid()
        {
            ClearRules();
            Validate();
            return !_rules.Any();
        }
    }
}
