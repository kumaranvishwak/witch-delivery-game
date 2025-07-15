using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Villager : MonoBehaviour
{
    private EnvironmentRepeater environmentRepeater;

    private void Start()
    {
        environmentRepeater = FindObjectOfType<EnvironmentRepeater>();
        if (environmentRepeater == null)
        {
            Debug.LogWarning("EnvironmentRepeater not found in the scene!");
        }
    }

    private void Update()
    {
        environmentRepeater = FindObjectOfType<EnvironmentRepeater>();
        if (environmentRepeater == null)
        {
            Debug.LogWarning("EnvironmentRepeater not found in the scene!");
        }

        if (environmentRepeater != null)
        {
            transform.Translate(Vector3.right * environmentRepeater.moveSpeed * Time.deltaTime);
        }

        if (transform.position.z < -20f)
        {
            Destroy(gameObject);
        }
    }
}
