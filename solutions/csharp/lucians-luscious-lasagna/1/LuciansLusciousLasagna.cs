class Lasagna
{
    public int ExpectedMinutesInOven() => 40;
    
    public int RemainingMinutesInOven(int timeOven) => ExpectedMinutesInOven() - timeOven;
    

    public int PreparationTimeInMinutes(int layers) => layers*2;
    

    public int ElapsedTimeInMinutes(int layers, int timeOven)=>PreparationTimeInMinutes(layers) + timeOven;
    
}
