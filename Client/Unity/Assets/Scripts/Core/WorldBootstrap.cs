using UnityEngine;

public class WorldBootstrap : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        RenderSettings.ambientLight = new Color(0.35f,0.38f,0.45f);
        CreateGround();
        CreateRoad();
        CreateBuildings();
    }

    private void CreateGround()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Baku_TestWorld";
        ground.transform.localScale = new Vector3(400,1,400);
        ground.transform.position = new Vector3(0,-0.5f,0);
        ground.GetComponent<Renderer>().material.color = new Color(0.18f,0.22f,0.18f);
    }

    private void CreateRoad()
    {
        var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Central_Road";
        road.transform.localScale = new Vector3(20,0.05f,400);
        road.transform.position = new Vector3(0,0.03f,0);
        road.GetComponent<Renderer>().material.color = new Color(0.12f,0.12f,0.12f);
    }

    private void CreateBuildings()
    {
        for (int i=-5;i<=5;i++)
        {
            CreateBuilding(new Vector3(-35,i*35,0), new Vector3(18,Random.Range(12,28),20));
            CreateBuilding(new Vector3(35,i*35,0), new Vector3(18,Random.Range(12,28),20));
        }
    }

    private void CreateBuilding(Vector3 position,Vector3 scale)
    {
        var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = "City_Building";
        building.transform.localScale = scale;
        building.transform.position = position + Vector3.up*scale.y*0.5f;
        building.GetComponent<Renderer>().material.color = new Color(0.42f,0.45f,0.48f);
    }
}
