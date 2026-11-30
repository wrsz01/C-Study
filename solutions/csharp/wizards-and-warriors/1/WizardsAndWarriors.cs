abstract class Character(string characterType)
{
    protected string _CharacterType = characterType;

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        return false;
    }

    public override string ToString()
    {
        return $"Character is a {_CharacterType}";
    }
}

class Warrior : Character
{
    public Warrior() : base("Warrior")
    {
    }

    public override int DamagePoints(Character target)
    {
        return target.Vulnerable() ? 10 : 6;
    }
}

class Wizard : Character
{
    private bool _IsReady = false;
    public Wizard() : base("Wizard")
    {
    }

    public override int DamagePoints(Character target)
    {
        return _IsReady ? 12 : 3;
    }

    public override bool Vulnerable()
    {
        return !_IsReady;
    }

    public void PrepareSpell()
    {
        _IsReady = true;
    }
}
