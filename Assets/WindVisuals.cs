using System.Collections.Generic;
using UnityEngine;

public class WindVisuals : MonoBehaviour
{
    public Sprite windSprite;
    public int poolSize = 200;
    public int roomsRadius = 2; 
    public float alphaMin = 0.04f;
    public float alphaMax = 0.18f;
    public float length = 1f; 
    public float idleDrift = 0.02f;
    public float stretchFactor = 0.02f; 

    Camera cam;
    List<Transform> pool = new List<Transform>();
    Vector2[] vel;
    float[] curW;
    float[] alphaCur;
    float[] phase;
    public UnityEngine.Vector2Int windRoom = new UnityEngine.Vector2Int(-1, -1);
    public float windAngleDeg = 0f;
    public float windStrength = 50f;
    public float wrapMargin = 0.05f;
    public AudioClip windClip;
    public float windVolume = 1f;

    AudioSource windSource;
    bool wasPlayerInside = false;
    public float windDecay = 0.6f; 
    float windDecayTimer = 0f;

    void Start()
    {
        cam = Camera.main;
        windSource = gameObject.AddComponent<AudioSource>();
        windSource.playOnAwake = false;
        windSource.loop = true;
        windSource.volume = windVolume;
        if (windSprite == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            windSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        }

        vel = new Vector2[poolSize];
        curW = new float[poolSize];
        alphaCur = new float[poolSize];
        phase = new float[poolSize];

        var cm = CameraManager.Instance;
        float mapHalfW = cm.roomWidth * roomsRadius;
        float mapHalfH = cm.roomHeight * roomsRadius;

        for (int i = 0; i < poolSize; i++)
        {
            var go = new GameObject("windLine");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = windSprite;
            sr.sortingOrder = 1000;
            sr.color = new Color(1, 1, 1, 0);

            float x = Random.Range(-mapHalfW, mapHalfW);
            float y = Random.Range(-mapHalfH, mapHalfH);
            go.transform.position = new Vector3(x, y, 0);

            float w = length * Random.Range(0.6f, 1.2f);
            float h = Random.Range(0.6f, 1.0f);
            go.transform.localScale = new Vector3(w, h, 1f);

            go.SetActive(true);
            pool.Add(go.transform);

            vel[i] = Random.insideUnitCircle * idleDrift;
            curW[i] = w;
            alphaCur[i] = Random.Range(alphaMin, alphaMax);
            phase[i] = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    void Update()
    {
        var playerRoom = CameraManager.Instance.playerRef.currentRoom;
        Vector3 playerPos = CameraManager.Instance.playerRef.transform.position;
        var cm = CameraManager.Instance;
        float mapHalfW = cm.roomWidth * roomsRadius;
        float mapHalfH = cm.roomHeight * roomsRadius;
        bool playerInside = (playerRoom.x == windRoom.x && playerRoom.y == windRoom.y);
        float effAngle = windAngleDeg * Mathf.Deg2Rad;
        float effMag = windStrength;
        var sceneEff = FindObjectOfType<AreaEffector2D>();
        if (sceneEff != null)
        {
            effAngle = sceneEff.forceAngle * Mathf.Deg2Rad;
            effMag = Mathf.Abs(sceneEff.forceMagnitude) / 15;
        }
        Bounds effBounds = new Bounds();
        if (playerInside)
        {
            var roomCenter = new Vector3(windRoom.x * cm.roomWidth, windRoom.y * cm.roomHeight, 0);
            effBounds = new Bounds(roomCenter, new Vector3(cm.roomWidth, cm.roomHeight, 1f));
        }

        if (playerInside && !wasPlayerInside)
        {
            if (windClip != null && windSource != null)
            {
                if (windSource.clip != windClip) windSource.clip = windClip;
                windSource.volume = windVolume;
                windSource.loop = true;
                windSource.Play();
            }
        }
        else if (!playerInside && wasPlayerInside)
        {
            windDecayTimer = windDecay;
            if (windSource != null && windSource.isPlaying)
                windSource.Stop();
        }
        wasPlayerInside = playerInside;

        if (windDecayTimer > 0f) windDecayTimer = Mathf.Max(0f, windDecayTimer - Time.deltaTime);
        for (int i = 0; i < pool.Count; i++)
        {
            var t = pool[i];
            if (!playerInside)
            {
                if (windDecayTimer > 0f)
                {
                    Vector3 flow = new Vector3(Mathf.Cos(effAngle), Mathf.Sin(effAngle), 0f).normalized * effMag * stretchFactor;
                    float fade = windDecayTimer / Mathf.Max(0.0001f, windDecay);
                    vel[i] = Vector2.Lerp(vel[i], Random.insideUnitCircle * 0.02f, Time.deltaTime * 2f);
                    t.position += (flow * fade + (Vector3)vel[i]) * Time.deltaTime * 50f;

                    curW[i] = Mathf.Lerp(curW[i], length * 0.9f, Time.deltaTime * 2f);
                    float h = 0.8f + Mathf.Sin(Time.time * 2f + phase[i]) * 0.08f;
                    t.localScale = new Vector3(curW[i], h, 1f);
                    alphaCur[i] = Mathf.Lerp(alphaCur[i], alphaMin + (alphaMax - alphaMin) * 0.5f, Time.deltaTime * 2f);
                    t.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, alphaCur[i]);
                }
                else
                {
                    if (Random.value < 0.01f) vel[i] = Random.insideUnitCircle * idleDrift;
                    vel[i] = Vector2.Lerp(vel[i], Random.insideUnitCircle * idleDrift, Time.deltaTime * 0.5f);
                    t.position += (Vector3)vel[i] * Time.deltaTime * 30f; // make visible

                    curW[i] = Mathf.Lerp(curW[i], length * 0.9f, Time.deltaTime * 1.5f);
                    float h = 0.8f + Mathf.Sin(Time.time * 1.2f + phase[i]) * 0.08f;
                    t.localScale = new Vector3(curW[i], h, 1f);
                    alphaCur[i] = Mathf.Lerp(alphaCur[i], alphaMin + (alphaMax - alphaMin) * 0.5f, Time.deltaTime * 0.8f);
                    t.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, alphaCur[i]);
                }
            }
            else
            {
                Vector3 flow = new Vector3(Mathf.Cos(effAngle), Mathf.Sin(effAngle), 0f).normalized * effMag * stretchFactor;
                vel[i] = Vector2.Lerp(vel[i], Random.insideUnitCircle * 0.02f, Time.deltaTime * 2f);
                t.position += (flow + (Vector3)vel[i]) * Time.deltaTime * 50f;

                float targetW = length * (2f + effMag * 0.6f);
                curW[i] = Mathf.Lerp(curW[i], targetW, Time.deltaTime * 10f);
                float h = 0.8f + Mathf.Sin(Time.time * 3f + phase[i]) * 0.08f;
                t.localScale = new Vector3(curW[i], h, 1f);
                alphaCur[i] = Mathf.Lerp(alphaCur[i], alphaMax, Time.deltaTime * 6f);
                t.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, alphaCur[i]);

                if (t.position.x > mapHalfW + wrapMargin) t.position = new Vector3(-mapHalfW - wrapMargin, t.position.y, 0);
                if (t.position.x < -mapHalfW - wrapMargin) t.position = new Vector3(mapHalfW + wrapMargin, t.position.y, 0);
                if (t.position.y > mapHalfH + wrapMargin) t.position = new Vector3(t.position.x, -mapHalfH - wrapMargin, 0);
                if (t.position.y < -mapHalfH - wrapMargin) t.position = new Vector3(t.position.x, mapHalfH + wrapMargin, 0);
            }

            var pos = t.position;
        }
    }
}
