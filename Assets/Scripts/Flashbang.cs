using System.Collections;
using UnityEngine;

public class Flashbang : MonoBehaviour
{
    public new GameObject light;
    public void Flash()
    {
        StartCoroutine(Bang());
    }

    IEnumerator Bang()
    {
        light.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        light.SetActive(false);
    }
}
