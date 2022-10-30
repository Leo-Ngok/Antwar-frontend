using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Models
{
    [ExecuteAlways]
    public class TileShapeController : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
            // TODO: change coordinates description giving the 6 vertices
            // should have size of 6
            Mesh mesh = new Mesh();
            Vector3[] vertices = new Vector3[]
            {
                new Vector3(0,0,0),
                new Vector3(-4,0,0),
                new Vector3(0,4,0)
            };
            // one to one correspondence of vertices (in counter-clockwise manner, so
            // just write 0,1,2,3,......
            // if points are organzied in counter-clockwise manner (in vertices)
            int[] triangles = { 0, 1, 2 };
            mesh.name = "Hexagon_mesh";
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            this.GetComponent<MeshFilter>().mesh = mesh;
            this.GetComponent<MeshCollider>().sharedMesh = mesh;
        }

        // Update is called once per frame
        void Update()
        {
        }
    }

}
