using System;

namespace RuleEngineApp.Interfaces
{
    delegate void RuleCheck(IEntity entity);
    interface IEntity
    {
        int Id { get; }
        string EntityType { get; }
    }
}
