using System.Collections;
using DG.Tweening;
using Photon.Deterministic;
using Quantum;
using UnityEngine;
using UnityEngine.UI;
public class DamageableView : QuantumEntityViewComponent
{
    [SerializeField] private Image healthIamge;

    private Tween _twwen;

    public override void OnActivate(Frame frame)
    {
        base.OnActivate(frame);
        QuantumEvent.Subscribe<EventDamageableHealthUpdate>(this, DamageableHit);
    } 

    public override void OnDeactivate()
    {
        base.OnDeactivate();
        QuantumEvent.UnsubscribeListener(this);
    } 

    private void DamageableHit(EventDamageableHealthUpdate callback)
    {
        if(EntityRef != callback.entityRef) return;
        _twwen?.Kill();
        healthIamge.DOFillAmount((callback.currentHealth/ callback.maxHealth).AsFloat, 1f);
        //StartCoroutine(UpdateHealthUI(callback.maxHealth, callback.currentHealth));
    }
    /*
    private IEnumerator UpdateHealthUI(FP maxHealth, FP currentHealth)
    {
        float percentatge = (currentHealth / maxHealth).AsFloat;
        while(!Mathf.Approximately(percentatge, healthIamge.fillAmount))
        {
            healthIamge.fillAmount = Mathf.Lerp(percentatge, healthIamge.fillAmount, 0.1f);
            yield return null;
        }
    }
    */
}