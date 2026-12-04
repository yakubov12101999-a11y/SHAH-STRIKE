
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public int mapSize = 100;

    void Start()
    {
        CreateGround();
        CreateBuildings();
    }

    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(
            PrimitiveType.Plane
        );

        ground.transform.localScale =
            new Vector3(10, 1, 10);

        ground.name = "Battlefield";
    }

    void CreateBuildings()
    {
        for (int i = 0; i < 10; i++)
        {
            GameObject house = GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

            house.transform.position = new Vector3(
                Random.Range(-40, 40),
                2,
                Random.Range(-40, 40)
            );

            house.transform.localScale =
                new Vector3(6, 4, 6);

            house.name = "Military House";
        }
    }
}
