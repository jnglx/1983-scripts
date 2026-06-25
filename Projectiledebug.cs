using UnityEngine;

/// <summary>
/// Вешается на prefab снаряда — рисует линию траектории в Scene View.
/// Также при выстреле логирует откуда летит снаряд и куда.
/// Убери после отладки.
/// </summary>
public class ProjectileDebug : MonoBehaviour
{
    [Tooltip("Цвет линии траектории")]
    public Color trailColor = Color.red;

    private Vector3 _startPos;
    private Rigidbody _rb;
    private LineRenderer _line;

    void Start()
    {
        _startPos = transform.position;
        _rb = GetComponent<Rigidbody>();

        // LineRenderer для траектории
        _line = gameObject.AddComponent<LineRenderer>();
        _line.startWidth = 0.05f;
        _line.endWidth = 0.05f;
        _line.material = new Material(Shader.Find("Sprites/Default"));
        _line.startColor = trailColor;
        _line.endColor = new Color(trailColor.r, trailColor.g, trailColor.b, 0.2f);
        _line.positionCount = 1;
        _line.SetPosition(0, _startPos);

        Debug.Log($"[ProjectileDebug] Снаряд создан." +
                  $"\n  Позиция: {_startPos}" +
                  $"\n  Направление: {transform.forward}" +
                  $"\n  Скорость: {(_rb != null ? _rb.linearVelocity.magnitude : 0):F1} м/с" +
                  $"\n  Вектор velocity: {(_rb != null ? _rb.linearVelocity : Vector3.zero)}");
    }

    void Update()
    {
        // Добавляем точку трейла каждый кадр
        _line.positionCount++;
        _line.SetPosition(_line.positionCount - 1, transform.position);
    }

    void OnCollisionEnter(Collision col)
    {
        float dist = Vector3.Distance(_startPos, transform.position);
        Debug.Log($"[ProjectileDebug] Попадание!" +
                  $"\n  Объект: {col.gameObject.name}" +
                  $"\n  Дистанция от старта: {dist:F1} м" +
                  $"\n  Точка попадания: {col.GetContact(0).point}");
    }
}

