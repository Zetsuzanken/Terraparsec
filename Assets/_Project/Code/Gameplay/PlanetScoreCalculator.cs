using UnityEngine;

public static class PlanetScoreCalculator
{
    private const float ORBIT_EARTH = 1.0f;
    private const float ROTATION_EARTH = 24f;
    private const float ECC_EARTH = 0.0167f;
    private const float MASS_EARTH = 1f;
    private const float RADIUS_EARTH = 1f;
    private const float DENSITY_EARTH = 5.5f;
    private const float GRAVITY_EARTH = 9.81f;
    private const float PRESSURE_EARTH = 1.0f;
    private const float KELVIN_OFFSET = 273.15f;
    private const float TEMP_EARTH = 288.15f;

    private const float ORBIT_MIN_BROAD = 0.5f;
    private const float ORBIT_MAX_BROAD = 3.4f;
    private const float ORBIT_MIN_HAB = 0.99f;
    private const float ORBIT_MAX_HAB = 1.7f;

    private const float ROTATION_MIN_BROAD = 12f;
    private const float ROTATION_MAX_BROAD = 48f;
    private const float ROTATION_MIN_HAB = 18f;
    private const float ROTATION_MAX_HAB = 36f;

    private const float ECC_MIN_BROAD = 0.0017f;
    private const float ECC_MAX_BROAD = 0.116f;
    private const float ECC_MIN_HAB = 0.0034f;
    private const float ECC_MAX_HAB = 0.058f;

    private const float MASS_MIN_BROAD = 0.25f;
    private const float MASS_MAX_BROAD = 20f;
    private const float MASS_MIN_HAB = 0.5f;
    private const float MASS_MAX_HAB = 10f;

    private const float RADIUS_MIN_BROAD = 0.4f;
    private const float RADIUS_MAX_BROAD = 4.4f;
    private const float RADIUS_MIN_HAB = 0.8f;
    private const float RADIUS_MAX_HAB = 2.2f;

    private const float PRESSURE_MIN_BROAD = 0.5f;
    private const float PRESSURE_MAX_BROAD = 2f;
    private const float PRESSURE_MIN_HAB = 0.75f;
    private const float PRESSURE_MAX_HAB = 1.5f;

    private const float TEMP_MIN_BROAD = 273.15f;
    private const float TEMP_MAX_BROAD = 323.15f;
    private const float TEMP_MIN_HAB = 280.65f;
    private const float TEMP_MAX_HAB = 298.15f;

    private const int TIER_1 = 100;
    private const int TIER_2 = 75;
    private const int TIER_3 = 50;
    private const int TIER_4 = 25;
    private const int TIER_5 = 0;

    public readonly struct Result
    {
        public readonly int[] Parameters;
        public readonly int Total;

        public Result(int[] parameters, int bonus)
        {
            Parameters = parameters;
            Total = bonus;
            foreach (int points in parameters)
            {
                Total += points;
            }
        }
    }

    // Parameter order matches the labels on the score panel.
    public static Result ScorePlanet(Planet p, int bonus)
    {
        int[] parameters =
        {
            ScoreOrbit(p.orbitalDistance),
            ScoreRotation(p.rotationPeriod),
            ScoreEccentricity(p.eccentricity),
            ScoreMass(p.mass),
            ScoreRadius(p.radius),
            ScoreDensity(p),
            ScoreGravity(p),
            ScoreAtmosphere(p),
            ScorePressure(p.surfacePressure),
            ScoreTemperature(p.averageSurfaceTemperature)
        };

        return new Result(parameters, bonus);
    }

    private static int ScoreRange(float value, float earth, float minBroad, float maxBroad, float minHab, float maxHab)
    {
        if (value < minBroad || value > maxBroad)
        {
            return TIER_5;
        }

        if (value < minHab || value > maxHab)
        {
            return TIER_4;
        }

        float difference = Mathf.Abs(value - earth);

        return difference <= earth * 0.1f ? TIER_1 : difference <= earth * 0.25f ? TIER_2 : TIER_3;
    }

    private static int ScoreDifference(float value, float earth)
    {
        float pctDiff = Mathf.Abs(value - earth) / earth * 100f;

        return pctDiff <= 10f ? TIER_1 : pctDiff <= 25f ? TIER_2 : pctDiff <= 50f ? TIER_3 : pctDiff <= 100f ? TIER_4 : TIER_5;
    }

    public static int ScoreOrbit(float orbitVal)
    {
        return ScoreRange(orbitVal, ORBIT_EARTH, ORBIT_MIN_BROAD, ORBIT_MAX_BROAD, ORBIT_MIN_HAB, ORBIT_MAX_HAB);
    }

    public static int ScoreRotation(float rotVal)
    {
        return ScoreRange(rotVal, ROTATION_EARTH, ROTATION_MIN_BROAD, ROTATION_MAX_BROAD, ROTATION_MIN_HAB, ROTATION_MAX_HAB);
    }

    public static int ScoreEccentricity(float eccVal)
    {
        return ScoreRange(eccVal, ECC_EARTH, ECC_MIN_BROAD, ECC_MAX_BROAD, ECC_MIN_HAB, ECC_MAX_HAB);
    }

    public static int ScoreMass(float massVal)
    {
        return ScoreRange(massVal, MASS_EARTH, MASS_MIN_BROAD, MASS_MAX_BROAD, MASS_MIN_HAB, MASS_MAX_HAB);
    }

    public static int ScoreRadius(float radiusVal)
    {
        return ScoreRange(radiusVal, RADIUS_EARTH, RADIUS_MIN_BROAD, RADIUS_MAX_BROAD, RADIUS_MIN_HAB, RADIUS_MAX_HAB);
    }

    public static int ScoreDensity(Planet p)
    {
        return ScoreDifference(p.Density, DENSITY_EARTH);
    }

    public static int ScoreGravity(Planet p)
    {
        return ScoreDifference(p.SurfaceGravity, GRAVITY_EARTH);
    }

    public static int ScoreAtmosphere(Planet p)
    {
        return p.hasAtmosphere && p.generatedAsHabitable ? TIER_1 : TIER_5;
    }

    public static int ScorePressure(float pVal)
    {
        return ScoreRange(pVal, PRESSURE_EARTH, PRESSURE_MIN_BROAD, PRESSURE_MAX_BROAD, PRESSURE_MIN_HAB, PRESSURE_MAX_HAB);
    }

    public static int ScoreTemperature(float tVal)
    {
        // Compared in Celsius: percentages of Kelvin covered the whole habitable range.
        return ScoreRange(tVal - KELVIN_OFFSET, TEMP_EARTH - KELVIN_OFFSET,
            TEMP_MIN_BROAD - KELVIN_OFFSET, TEMP_MAX_BROAD - KELVIN_OFFSET,
            TEMP_MIN_HAB - KELVIN_OFFSET, TEMP_MAX_HAB - KELVIN_OFFSET);
    }
}
