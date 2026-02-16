using System;
using UnityEngine;

public class CamaraFollower : MonoBehaviour
{
   [SerializeField] private WorldBounds worldBoundsObject; // An invisible game object that defines world border
   [SerializeField] private Transform target; // Player's transform
   private Vector3 _offset; // Vector offset between player's game object and the camera's object
   private float _halfWidth;  // Lenght of the camera's half height
   private float _halfHeight; // // Lenght of the camera's half width
   private Bounds _worldBounds;
   private void Start()
   {
      Camera cam = GetComponent<Camera>();

      _halfHeight = cam.orthographicSize; 
      _halfWidth = _halfHeight * cam.aspect; 
      _offset = transform.position - target.position;
      _worldBounds = worldBoundsObject.GetBounds();
   }
   private void LateUpdate() => CameraLimits();
   private void FixedUpdate() => FollowThePlayer();
   private void FollowThePlayer()
   {
      transform.position = target.position + _offset;
   }
   /// <summary>
   /// Limits the cameras position within background bounds
   /// </summary>
   private void CameraLimits()
   {
      Vector3 targetPosition = target.position; // Player's position
      float clampedX = Mathf.Clamp(
         targetPosition.x,
         _worldBounds.min.x + _halfWidth,
         _worldBounds.max.x - _halfWidth);
      float clampedY = Mathf.Clamp(
         targetPosition.y,
         _worldBounds.min.y + _halfHeight,
         _worldBounds.max.y - _halfHeight);
      transform.position = new Vector3(clampedX, clampedY, transform.position.z);
   }
}
