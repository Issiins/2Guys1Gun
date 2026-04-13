using System;
using Mirror;
using UnityEngine;

public class CamaraFollower : MonoBehaviour
{
   [SerializeField] private WorldBounds worldBoundsObject; // An invisible game object that defines world border
   private Transform _target; // Player's transform
   private Vector3 _offset; // Vector offset between player's game object and the camera's object
   private float _halfWidth;  // Lenght of the camera's half height
   private float _halfHeight; // // Lenght of the camera's half width
   private Bounds _worldBounds;
   private Camera _cam;
   private void Start()
   {
      _cam = GetComponent<Camera>();
      _halfHeight = _cam.orthographicSize; 
      _halfWidth = _halfHeight * _cam.aspect;
   }
   private void LateUpdate() => CameraLimits();
   private void FixedUpdate() => FollowThePlayer();
   private void FollowThePlayer()
   {
      if (_target is null) return;
      transform.position = _target.position + _offset;
   }
   /// <summary>
   /// Limits the cameras position within background bounds
   /// </summary>
   private void CameraLimits()
   {
      if (worldBoundsObject is null || _target is null) return;
      _worldBounds = worldBoundsObject.GetBounds();
      Vector3 targetPosition = _target?.position ?? transform.position; 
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

   public void SetTarget(Transform target)
   {
      _target = target ?? transform;
      _offset = transform.position - _target.position;
      enabled = true;
   }
   public void SetBounds(WorldBounds bounds)
   {
      worldBoundsObject = bounds;
      //_worldBounds = worldBoundsObject.GetBounds();
      enabled = true;
   }
}
