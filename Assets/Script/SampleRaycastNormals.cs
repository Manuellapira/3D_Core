using UnityEngine;

namespace Script
{
    public class SampleRaycastNormals : MonoBehaviour
    {
        public Transform objectToPlace;
        public Camera gameCamera;

        private void Update()
        {
            Ray ray = gameCamera. ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
        
            if (Physics.Raycast(ray, out hit))
            {
                objectToPlace.position = hit.point;
                objectToPlace.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
            }
        }
    }
}
