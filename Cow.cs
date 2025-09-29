using UnityEngine;

public class Cow : Animal
{

    private float milk;

    public override void Init(string name)
    {
        base.Init(name);
        PreferredFood = FoodType.Hay; 
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Moo!");
    }

    public override void Produce()
    {
        if (Happiness > 70)
        {
            float produced = Happiness / 10f;
            milk += produced;
            Debug.Log($"{Name} produced {produced:F1} milk. Total={milk:F1}");
        }
        else
        {
            Debug.Log($"{Name} is unhappy, no milk.");
        }
    }

    
}
