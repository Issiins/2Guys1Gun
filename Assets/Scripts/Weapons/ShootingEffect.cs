using System.Collections;
using UnityEngine;

namespace Weapons
{
    public class ShootingEffect : MonoBehaviour
    {
        [SerializeField] private LineRenderer lineRenderer;
        [SerializeField] private float speed = 50f;
        [SerializeField] private float trailLength = 2f;
    
        public void Shoot(Vector2 start, Vector2 end) => StartCoroutine(AnimateLine(start, end));

        private IEnumerator AnimateLine(Vector2 start, Vector2 end)
        {
            lineRenderer.enabled = true;
            float distance = Vector2.Distance(start, end);
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime * speed / distance;
                lineRenderer.SetPosition(0, Vector2.Lerp(start, end, Mathf.Max(0, t - trailLength / distance)));
                lineRenderer.SetPosition(1, Vector2.Lerp(start, end, t));
                yield return null;
            }
            lineRenderer.enabled = false;
        }
    }
}