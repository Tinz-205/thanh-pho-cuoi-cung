public abstract class State {
    protected readonly EnemyBrain brain;

    protected State(EnemyBrain brain) {
        this.brain = brain;
    }

    public virtual void Enter() { }
    public abstract void Execute();
    public virtual void Exit() { }

    /// <summary>Animation Event báo đòn đánh vừa kết thúc.</summary>
    public virtual void OnAttackFinished() { }
}
