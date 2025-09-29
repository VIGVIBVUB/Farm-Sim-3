using UnityEngine;

public class Chicken : Animal
{
    private int eggs;

    public override void Init(string name)
    {
        base.Init(name);
        PreferredFood = FoodType.Grain; 
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Ekk!");
    }

    public override void Produce()
    {
        int produced = 0;
        if (Happiness > 80) produced = 3;
        else if (Happiness > 50) produced = 2;

        eggs += produced;
        Debug.Log($"{Name} produced {produced} eggs. Total={eggs}");
    }

    

}
