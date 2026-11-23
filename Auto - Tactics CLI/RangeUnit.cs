// Unidad a distancia: puede atacar desde cualquier posicion.
public abstract class RangeUnit : Unit
{
    protected RangeUnit(string name, int baseHealth, int baseDamage, int cost, int stars)
        : base(name, baseHealth, baseDamage, cost, stars)
    {
    }
 
    public override bool CanAttackFrom(int position)
    {
        // Caulquier posicion.
        return true;
    }
}