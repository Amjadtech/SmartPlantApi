namespace SmartPlantApi.Services
{
    public class LightLevelService
    {
        public string GetStatus(double lightLevel,double minLight, double maxLight)
        {
            if (lightLevel < minLight)
            {
                return "Lavt";
            }

            if (lightLevel > maxLight)
            {
                return "Højt";
            }

            return "Passende";
        }


    }
}
