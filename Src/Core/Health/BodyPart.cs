 using Astrophobia.BuffManage;
 using Godot;

 namespace Astrophobia.Heal;
public class BodyPartBase
{
    public StringName Id { get; set; }
    public BodyPartType Type { get; set; }
    public BuffManage<Heal> Buffs;
    public bool IsMissing;
    public float MuscleIntegrity;
    public float SkinIntegrity;
    public float BleedingRate;
    public float ContaminationLevel;
    public float TissueTemperature;
}
