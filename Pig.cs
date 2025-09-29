using UnityEngine;

public class Pig : Animal
{
    private int truffles;

    public override void Init(string name)
    {
        base.Init(name);
        PreferredFood = FoodType.Vegetable; 
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Oink!");
    }

    public override void Produce()
    {
        int produced = (Happiness > 60) ? Happiness / 20 : 0;
        truffles += produced;
        Debug.Log($"{Name} found {produced} truffles. Total={truffles}");
    }   

}
