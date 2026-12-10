
using UnityEngine;

public class PlanetOrbit : MonoBehaviour
{
    // Escala visual: 1 AU equivale a 12 unidades de Unity.
    private const float UnityUnitsPerAU = 12f;

    [Header("Referencias")]
    [SerializeField] private Transform _sun;

    [Header("Datos orbitales")]
    [Min(0f)]
    [SerializeField] private float _semiMajorAxisAU = 1f;

    [Range(0f, 0.99f)]
    [SerializeField] private float _eccentricity = 0.0167f;

    [Min(0f)]
    [SerializeField] private float _orbitalPeriodDays = 365.26f;

    [SerializeField] private float _inclinationDegrees;
    [SerializeField] private float _startingMeanAnomalyDegrees;

    [Header("Velocidad de simulacion")]
    [SerializeField] private float _simulatedDaysPerSecond = 1f;

    private double _elapsedDays;

    private void Update()
    {
        if (_sun == null ||
            _orbitalPeriodDays <= 0f ||
            _semiMajorAxisAU <= 0f)
        {
            return;
        }

        _elapsedDays += Time.deltaTime * _simulatedDaysPerSecond;

        // Convertir AU a unidades de Unity.
        float a = _semiMajorAxisAU * UnityUnitsPerAU;

        // Anomalia media.
        double meanMotion = 2.0 * System.Math.PI / _orbitalPeriodDays;

        float meanAnomaly = Mathf.Repeat(
            _startingMeanAnomalyDegrees * Mathf.Deg2Rad
            + (float)(meanMotion * _elapsedDays),
            2f * Mathf.PI
        );

        // Resolver la ecuacion de Kepler.
        float eccentricAnomaly = meanAnomaly;

        for (int i = 0; i < 8; i++)
        {
            float f = eccentricAnomaly - _eccentricity * Mathf.Sin(eccentricAnomaly) - meanAnomaly;
            float fp = 1f - _eccentricity * Mathf.Cos(eccentricAnomaly);

            eccentricAnomaly -= f / fp;
        }

        // Posicion en el plano orbital.
        float x = a * (Mathf.Cos(eccentricAnomaly) - _eccentricity);

        float z = a * Mathf.Sqrt(
            1f - _eccentricity * _eccentricity
        ) * Mathf.Sin(eccentricAnomaly);

        Vector3 position = new Vector3(x, 0f, z);

        // Aplicar inclinacion orbital.
        position = Quaternion.Euler(
            _inclinationDegrees, 0f, 0f
        ) * position;

        // Cada planeta se posiciona respecto al Sol.
        transform.position = _sun.position + position;
    }
}
