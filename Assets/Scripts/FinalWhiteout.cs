using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FinalWhiteout : MonoBehaviour
{
    public GameObject whiteoutPanel;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(WhiteoutSequence());
        }
    }
    IEnumerator WhiteoutSequence()
    {
        whiteoutPanel.SetActive(true);
        Image canvasGroup = whiteoutPanel.GetComponent<Image>();
        float time = 0f;
        while (time < 1.3f)
        {
            canvasGroup.color = new Color(canvasGroup.color.r, canvasGroup.color.g, canvasGroup.color.b, time / 1.3f);
            time += Time.deltaTime;
            yield return null;
        }
        canvasGroup.color = new Color(canvasGroup.color.r, canvasGroup.color.g, canvasGroup.color.b, 1f);
    }
}
