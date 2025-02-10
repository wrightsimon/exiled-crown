using UnityEngine;

public class CharacterEquipHandler : MonoBehaviour
{
    [SerializeField] GameObject m_MainHandSocket;
    [SerializeField] GameObject m_OffHandSocket;

    [SerializeField] int m_MeleeType;
    Animator m_Animator;
    bool m_HasAnimator;

    void Awake() 
    {
        m_HasAnimator = TryGetComponent(out m_Animator);

        if (m_HasAnimator) 
        { 
            m_Animator.SetInteger("MeleeType_int", m_MeleeType);
        }
        
    }
}
