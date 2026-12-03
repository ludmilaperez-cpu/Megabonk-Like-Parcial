using UnityEngine;

public class InstantiateTouchSystem : MonoBehaviour
{
    [SerializeField] LayerMask _floorMask;
    [SerializeField] GameObject[] prefab;
    void Update()
    {
        //Input.touchCount;
        //Input.touches[i];
        //Input.touchSupported;
        //Input.multiTouchEnabled;

        if (Input.touchCount <= 0) return;

        for(int i = 0; i < Input.touchCount; i++)
        {
            Touch currentTouch = Input.touches[i];
            if(currentTouch.phase == TouchPhase.Began)
            {
                Ray touchRay = Camera.main.ScreenPointToRay(currentTouch.position);
                RaycastHit hit;

                if(Physics.Raycast(touchRay, out hit, 10000, _floorMask, QueryTriggerInteraction.Ignore))
                {
                    int random = Random.Range(0, prefab.Length);

                    GameObject spawnedObject = Instantiate(prefab[random]);
                    spawnedObject.transform.position = new Vector3(hit.point.x, hit.point.y + 0.75f, hit.point.z);
                }
            }
        }
    }
}
