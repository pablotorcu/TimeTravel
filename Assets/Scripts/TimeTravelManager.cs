using System.Collections.Generic;
using UnityEngine;

public class TimeTravelManager : MonoBehaviour
{
    public static float TimeScale;
    public static bool Recording;
    [SerializeField] private float _maxRecordingSeconds = 5f;
    private List<TimeTravelData> _travelData;

    private void Awake()
    {
        TimeScale = 1f;
        ResetTravelData();
        Application.targetFrameRate = 60;
    }

    public void AddTravelData(TimeTravelData tData)
    {
        _travelData.Add(tData);
        if (_travelData.Count >= _maxRecordingSeconds * 60f) //Ojo! esto guarda segundos de ACCIONES no de tiempo real, si queremos tiempo real hay que guardar cada frame
        {
            _travelData.RemoveAt(0);
        }
    }

    public List<TimeTravelData> GetTravelData() 
    {
        return _travelData;
    }

    public void ResetTravelData()
    {
        _travelData = new List<TimeTravelData>();
    }
}

[System.Serializable]
public class TimeTravelData
{
    public Vector2 position;
    public bool flipped;
    public float moment;

    public TimeTravelData(Vector2 position, bool flipped, float moment)
    {
        this.position = position;
        this.flipped = flipped;
        this.moment = moment;
    }
}