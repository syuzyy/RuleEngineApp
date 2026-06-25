using RuleEngineApp.Exceptions;
using RuleEngineApp.Interfaces;
using RuleEngineApp.Models;

namespace RuleEngineApp.Services
{
    class RuleEngine
    {
        internal Rule[] _rules;
        private int _count;

        public RuleEngine(int initialCapacity = 4)
        {
            if (initialCapacity <= 0)
                initialCapacity = 4;

            _rules = new Rule[initialCapacity];
            _count = 0;
        }

        public void AddRule(Rule rule)
        {
            if (_count == _rules.Length)
                Array.Resize(ref _rules, _rules.Length * 2);

            _rules[_count] = rule;
            _count++;
        }

        public void ValidateFailFast(IEntity entity)
        {
            for (int i = 0; i < _count; i++)
            {
                Rule rule = _rules[i];

                if (!rule.AppliesTo(entity))
                    continue;

                try
                {
                    rule.Check(entity);
                }
                catch (RuleViolationException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    throw new RuleViolationException(rule.Name, $"Rule error: {ex.Message}");
                }
            }
        }

        public void ValidateCollectAll(IEntity entity)
        {
            RuleViolationException[] violations = new RuleViolationException[0];

            for (int i = 0; i < _count; i++)
            {
                Rule rule = _rules[i];

                if (!rule.AppliesTo(entity))
                    continue;

                try
                {
                    rule.Check(entity);
                }
                catch (RuleViolationException rve)
                {
                    Array.Resize(ref violations, violations.Length + 1);
                    violations[violations.Length - 1] = rve;
                }
                catch (Exception ex)
                {
                    Array.Resize(ref violations, violations.Length + 1);
                    violations[violations.Length - 1] = new RuleViolationException(rule.Name, $"Rule error: {ex.Message}");
                }
            }

            if (violations.Length > 0)
                throw new EntityValidationException(entity, violations);
        }
    }
}
