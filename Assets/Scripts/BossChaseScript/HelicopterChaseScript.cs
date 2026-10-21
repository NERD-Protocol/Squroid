using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HelicopterChaseScript : MonoBehaviour
{
    [Header("Привязка к объектам")]
    [SerializeField] private Transform helicopterModel;
    [SerializeField] private Transform propeller;
    [SerializeField] private Transform ParentChasePositions;
    [SerializeField] private AudioSource helicopterEngine;
    [SerializeField] private GunController gun1Control;
    [SerializeField] private GunController gun2Control;

    [Header("Настройки визуала")]
    [SerializeField] private float maxFlyAmplitude = 0.5f;
    [SerializeField] private float flyFriquency = 1f;
    [SerializeField] private float anglePerSpeed = 1.5f;
    [SerializeField] private float maxAngle = 50f;
    [SerializeField] private float propellerSpinFriquency = 10f;

    [Header("Настройки погони")]
    [SerializeField] private float maxFlySpeed = 6f;
    [SerializeField] private float steerAccel = 20f;
    [SerializeField] private int nearestNeibours = 3;
    [SerializeField] private float toNewPointRadius = 1f;
    [SerializeField] private Vector2 pointPreference = new Vector2(0, 3);
    [SerializeField] private float retargetInterval = 1.5f;

    [Header("Настройки скорости и агрессивности выстрелов")]
    [SerializeField] private float fireSpeed = 1.2f;

    private Vector2 flyVelocity;
    public float angleOnMove { get; private set; }
    private Vector2 baseModelPos;
    private bool chaseStart = false;
    private Transform player;
    private int currentPoint = 0;
    private int prevPoint = -1;
    private int targetPoint = 0;
    private float retargetTimer = 0f;
    private Vector2[] chasePoints;
    private int[][] neibours;

    private void Awake()
    {
        baseModelPos = helicopterModel.localPosition;
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Transform[] buf = ParentChasePositions.GetComponentsInChildren<Transform>().Where(t => t != ParentChasePositions).ToArray();
        chasePoints = buf.Select(t => (Vector2)t.position).ToArray();

        neibours = new int[chasePoints.Length][];
        for(int i = 0; i < chasePoints.Length; i++)
        {
            List<int> pointIndex = new List<int>();
            for(int j = 0; j < chasePoints.Length; j++)
                if(j != i)
                    pointIndex.Add(j);
            pointIndex.Sort((a, b) => (chasePoints[i] - chasePoints[a]).sqrMagnitude.CompareTo((chasePoints[i] - chasePoints[b]).sqrMagnitude));
            neibours[i] = pointIndex.Take(nearestNeibours).ToArray();
        }

        for(int i = 0; i < neibours.Length;i++)
        {
            for(int j = 0;j < neibours[i].Length;j++)
            {
                int n = neibours[i][j];
                if (!neibours[n].Contains(i))
                {
                    List<int> row = new List<int>(neibours[n]);
                    row.Add(i);
                    neibours[n] = row.ToArray();
                }    
            }
        }
    }

    public void ActivateChase()
    {
        chaseStart = true;
        gun1Control.ChangeFriquencyShoot(fireSpeed);
        gun2Control.ChangeFriquencyShoot(fireSpeed);
        Retarget();
    }



    private void SteerTo(Vector2 target, float speed, float stopRadius)
    {
        Vector2 toTarget = target - (Vector2)transform.position;
        float range = toTarget.magnitude;
        float desireSpeed = speed;

        if (stopRadius > 0f && range < stopRadius)
        {
            desireSpeed = speed * (range / stopRadius);
        }

        Vector2 desired = toTarget.normalized * desireSpeed;
        flyVelocity = Vector2.MoveTowards(flyVelocity, desired, steerAccel * Time.deltaTime);
        transform.position += (Vector3)(flyVelocity * Time.deltaTime);
    }

    private void Update()
    {
        if (!chaseStart) return;
        retargetTimer -= Time.deltaTime;
        if(retargetTimer < 0)
        {
            retargetTimer = retargetInterval;
            Retarget();
        }

        if (Vector2.Distance(transform.position, chasePoints[currentPoint]) <= toNewPointRadius)
        {
            int next = PickNewPoint();
            if (next != currentPoint)
            {
                prevPoint = currentPoint;
                currentPoint = next;
            }
        }
        SteerTo(chasePoints[currentPoint], maxFlySpeed, toNewPointRadius);

        ModelVisualMove();
        SpinPropeller();
        ModelVisualRotate();
    }

    private float Score(int i) => (chasePoints[i] - ((Vector2)player.position + pointPreference)).sqrMagnitude;
    private void Retarget()
    {
        int best = targetPoint;
        float bestScore = float.MaxValue;
        for(int i = 0; i < chasePoints.Length; i++)
        {
            float score = Score(i);
            if (score < bestScore)//типо ищем самую ближайшую точку.
            {
                bestScore = score;
                best = i;
            }
        }
        targetPoint = best;
    }
    private int PickNewPoint()
    {
        if (currentPoint == targetPoint) return currentPoint;
        int best = -1;
        float nearest = float.MaxValue;
        float currentDist = (chasePoints[currentPoint] - chasePoints[targetPoint]).sqrMagnitude;
        foreach(int i in neibours[currentPoint])
        {
            if (i == prevPoint) continue;
            float dist = (chasePoints[i] - chasePoints[targetPoint]).sqrMagnitude;
            if (dist < nearest)
            {
                nearest = dist;
                best = i;
            }
        }
        if (best >= 0 && nearest < currentDist)
            return best;
        else
            return currentPoint;
    }

    public void StartEngine()
    {
        if(!helicopterEngine.isPlaying) helicopterEngine.Play();
    }

    public void StopEngine() => helicopterEngine.Stop();

    private void ModelVisualMove()
    {
        float flying = Mathf.Sin(Time.time * flyFriquency) * maxFlyAmplitude;
        helicopterModel.localPosition = baseModelPos + Vector2.up * flying;
    }

    private void SpinPropeller()
    {
        float propellerSpin = Mathf.Sin(Time.time * propellerSpinFriquency);

        Vector2 buf = propeller.localScale;
        buf.x = propellerSpin;
        propeller.localScale = buf;
    }

    private void ModelVisualRotate()
    {
        angleOnMove = Mathf.Clamp(flyVelocity.x * anglePerSpeed, -maxAngle, maxAngle);
        helicopterModel.localRotation = Quaternion.Euler(0, 0, -angleOnMove);
    }
}
