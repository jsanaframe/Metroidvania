using UnityEngine;

public class ControlAnimatorEnemis : MonoBehaviour
{
    public void GoblinLanzaAttack()
    {
        transform.parent.GetComponent<GoblinController>().GoblinLanza();
    }
    
    public void DemonioFuegoAttack()
    {
        transform.parent.GetComponent<DemonioController>().DemonioFuego();
    }

    public void BossSpikesAttack()
    {
        transform.parent.GetComponent<BossController>().ThrowSpikes();
    }
}
