using System.Collections;
using System.Text;
using TMPro;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour
{
    public static PlayerCombat instance;

    void Awake()
    {
        instance = this;
    }
    //[SerializeField] private 
    public int baseDamage = 10;
    private int damageModifier = 0;

    public float attackSpeed = 1f;
    public float attackCoolDown = 0f;
    const float combatCooldown = 1f;
    float lastAttackTime;
    public float attackDelay = 0.6f;

    public Animator animator; //no use at here

    public bool isNowAttacking = false;

    public bool InCombat { get; private set; }

    [Header("Inventory Slot")]
    InventorySlot[] slots;
    public Transform itemsParent;
    public Transform player;

    [Header("Ganyu")]
    public GameObject iceCube;
    public GameObject snowEffect;
    public float normSkillCD = 10f;
    private float currentNormCD = 0f;
    public float ultiCD = 30f;
    private float currentUltiCD = 0f;
    private bool isCountingNorm = false;
    private bool isCountingUlti = false;
    //public Image normImage;
    //public Image ultiImage;
    public TextMeshProUGUI textNorm;
    public TextMeshProUGUI textUlti;

/*    [Header("Wood Sword")]
    public float normCD_ws = 1f;
    private float currentNormCD_ws = 0f;
    public float ultiCD_ws = 2f;
    private float currentUltiCD_ws = 0f;
    private bool isCountingNorm_ws = false;
    private bool isCountingUlti_ws = false;*/

    [Header("up can delete, this is new")]
    public float[] skillsCD;
    public bool[] skillOnCD;

    public float[] ultisCD;
    public bool[] ultiOnCD;

    public float[] currentSkillCD;
    public float[] currentUltiCD2;

    public int currentWeaponNumber = 0;

    CharacterController controller;
    float lastDashTime = -Mathf.Infinity;
    Animator playerAnimator;

    void Start()
    {
        slots = itemsParent.GetComponentsInChildren<InventorySlot>();
        controller = GetComponent<CharacterController>();
        playerAnimator = GetComponent<Animator>();

        currentNormCD = normSkillCD;
        currentUltiCD = ultiCD;

        textNorm.gameObject.SetActive(false);
        textUlti.gameObject.SetActive(false);

        skillOnCD = new bool[skillsCD.Length];
        currentSkillCD = new float[skillsCD.Length];

        ultiOnCD = new bool[ultisCD.Length];
        currentUltiCD2 = new float[skillsCD.Length];

        currentSkillCD[currentWeaponNumber] = skillsCD[currentWeaponNumber];
    }

    void Update()
    {
        attackCoolDown -= Time.deltaTime;

        if (Time.time - lastAttackTime > combatCooldown)
        {
            InCombat = false;
        }

        //use skills
//        for (int i = 0; i < slots.Length; i++)
  //      {
    //        if (Input.GetKeyDown(KeyCode.Alpha1 + i))
      //      {
                //InventoryManager.Instance.SelectSlot(i);

        //        if (slots[i].item != null)
          //      {
                    if (Input.GetKeyDown(KeyCode.E))
                    {
                        if (InventoryManager.Instance.currentHoldingWeapon[0] == true)//if (slots[i].item.name == "Ganyu")
                        {
                        if (!skillOnCD[0])//if (isCountingNorm == false)
                        {
                            currentWeaponNumber = 0;
                            currentNormCD = currentSkillCD[0];
                            StartCoroutine(UseSkillGanyu());
                        }
                            
                        }
                        else if (InventoryManager.Instance.currentHoldingWeapon[1]) //else if (slots[i].item.name == "Wood Sword")
                        {
                            if (!skillOnCD[1])
                            {
                                currentWeaponNumber = 1;
                                currentNormCD = currentSkillCD[1];
                                
                                if(Time.time >= lastDashTime + skillsCD[1])
                                    StartCoroutine(UseSkillWS()); //Debug.Log("Wood sword skill e");
                            }
                        }
                    }


                    if (Input.GetKeyDown(KeyCode.Q))
                    {
                        if (InventoryManager.Instance.currentHoldingWeapon[0])//if (slots[i].item.name == "Ganyu")
                        {
                            if (!ultiOnCD[0])
                                Instantiate(snowEffect, player.position, Quaternion.identity);
                            //Debug.Log("You have item ganyu");
                        }

                        else if (InventoryManager.Instance.currentHoldingWeapon[1]) //else if (slots[i].item.name == "Wood Sword")
                        {
                           if (!ultiOnCD[1])
                            {
                                currentWeaponNumber = 1;
                                currentUltiCD = currentUltiCD2[1];
                                StartCoroutine(UseUltiWS());
                    
                            }
                        }
                    }
        //                }
        //              else
        //            {
        //              return;
        //        }
        //      break;
        //}

        //}


        //maybe can delete see first
        //if (InventoryManager.Instance.currentHoldingWeapon[0])
        //{
        //SetCDForDiffSkills(normSkillCD, currentNormCD, ultiCD, currentUltiCD, isCountingNorm, isCountingUlti);
        //-----cd of normal skill-----
/*        if (Input.GetKeyDown(KeyCode.E) && !skillOnCD[currentWeaponNumber])
        {
            skillOnCD[currentWeaponNumber] = true;
        }

        if (skillOnCD[currentWeaponNumber])
        {
            currentNormCD -= Time.deltaTime;

            textNorm.gameObject.SetActive(true);
            int currentNormCD2 = Mathf.RoundToInt(currentNormCD);
            textNorm.text = currentNormCD2.ToString();

            if (currentNormCD <= 0)
            {
                currentNormCD = normSkillCD;
                skillOnCD[currentWeaponNumber] = false;
                textNorm.gameObject.SetActive(false);
            }
        }*/


/*        //-----cd of ulti-----
        if (Input.GetKeyDown(KeyCode.Q) && !isCountingUlti)
            {
                isCountingUlti = true;
            }

            if (isCountingUlti)
            {
                currentUltiCD -= Time.deltaTime;

                textUlti.gameObject.SetActive(true);
                int currentUltiCD2 = Mathf.RoundToInt(currentUltiCD);
                textUlti.text = currentUltiCD2.ToString();

                if (currentUltiCD <= 0)
                {
                    currentUltiCD = ultiCD;
                    isCountingUlti = false;
                    textUlti.gameObject.SetActive(false);
                }
        }*/
    }

    void UpdateCooldownUI()
    {
        // 如果当前技能正在冷却
        if (skillOnCD[currentWeaponNumber])
        {
            // 更新进度条的填充量
            InventoryManager.Instance.skill1.fillAmount = currentSkillCD[currentWeaponNumber] / skillsCD[currentWeaponNumber];

            // 更新冷却时间文本
            int currentCooldown = Mathf.RoundToInt(currentSkillCD[currentWeaponNumber]);
            textNorm.text = currentCooldown.ToString();

            // 显示冷却时间文本
            textNorm.gameObject.SetActive(true);
        }
        else
        {
            // 如果当前技能没有在冷却，隐藏冷却时间文本
            InventoryManager.Instance.skill1.fillAmount = 0;
            textNorm.gameObject.SetActive(false);
        }
    }

    public void SetCDForDiffSkills(float norm, float currentNorm, float ulti, float currentUlti, bool isCountNorm, bool isCountUlti)
    {
        //-----cd of normal skill-----
        if (Input.GetKeyDown(KeyCode.E) && !isCountingNorm)
        {
            isCountingNorm = true;
        }

        if (isCountingNorm)
        {
            currentNormCD -= Time.deltaTime;

            //normImage.fillAmount = currentNormCD;
            //normImage.fillAmount -= Time.deltaTime;

            textNorm.gameObject.SetActive(true);
            int currentNormCD2 = Mathf.RoundToInt(currentNormCD);
            textNorm.text = currentNormCD2.ToString();

            if (currentNormCD <= 0)
            {
                currentNormCD = normSkillCD;
                isCountingNorm = false;
                textNorm.gameObject.SetActive(false);
            }
        }

        //-----cd of ulti-----
        if (Input.GetKeyDown(KeyCode.Q) && !isCountingUlti)
        {
            isCountingUlti = true;
        }

        if (isCountingUlti)
        {
            currentUltiCD -= Time.deltaTime;

            textUlti.gameObject.SetActive(true);
            int currentUltiCD2 = Mathf.RoundToInt(currentUltiCD);
            textUlti.text = currentUltiCD2.ToString();

            if (currentUltiCD <= 0)
            {
                currentUltiCD = ultiCD;
                isCountingUlti = false;
                textUlti.gameObject.SetActive(false);
            }
        }
    }

    public void Attack(CharacterStats target)
    {
        if (attackCoolDown <= 0f)
        {
            int totalDamage = baseDamage + damageModifier;
            target.TakeDamage(totalDamage);

            attackCoolDown = 1f / attackSpeed;
            InCombat = true;
            lastAttackTime = Time.time;

            Debug.Log("dealing damage to enemy");

            //animator.SetBool("isAttacking", true);

        }
        //else
        //animator.SetBool("isAttacking", false);

    }

    public IEnumerator AttackWithCD()
    {
        isNowAttacking = true;

        yield return new WaitForSeconds(1);

        isNowAttacking = false;
    }    

    public void AttackSnow(CharacterStats target)
    {
        if (attackCoolDown <= 0f)
        {
            target.TakeDamage(10);

            attackCoolDown = 1f / attackSpeed;
            InCombat = true;
            lastAttackTime = Time.time;
        }
    }

    IEnumerator ResetAttackAnimation()
    {
        yield return null;

        // 等待攻击动画完成
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        // 重置攻击动画状态
        animator.SetBool("isAttacking", false);
    }


    public void EquipItem(Item item)
    {
        damageModifier += item.damageModifier;
    }

    public void UnequipItem(Item item)
    {
        damageModifier -= item.damageModifier;
    }

    public IEnumerator UseSkillGanyu()
    {
        Instantiate(iceCube, player.position, Quaternion.identity);

        skillOnCD[0] = true;

        yield return new WaitForSeconds(skillsCD[0]);

        skillOnCD[0] = false;
    }

    public IEnumerator UseSkillWS()
    {
        //Instantiate(iceCube, player.position, Quaternion.identity);

        //Debug.Log("Using wodd sword skill :))))))");
        playerAnimator.SetBool("isDashing", true);
        StartCoroutine(AnimationDash());

        lastDashTime = Time.time;

        Vector3 dashDirection = transform.forward;
        Vector3 dashTarget = transform.position + dashDirection * 7f; //dashDuration

        float elapsedTime = 0;
        Vector3 startPosition = transform.position;

        while(elapsedTime < .2f)
        {
            controller.Move((dashTarget - startPosition) * (Time.deltaTime / .2f));
            elapsedTime += Time.deltaTime;
            
            yield return null;
        }

        controller.Move(dashTarget - transform.position);

        skillOnCD[1] = true;

        yield return new WaitForSeconds(skillsCD[1]);

        skillOnCD[1] = false;
    }

    public IEnumerator AnimationDash()
    {
        yield return new WaitForSeconds(.2f);
        playerAnimator.SetBool("isDashing", false);
    }

    public IEnumerator UseUltiWS()
    {
        Debug.Log("Using ulti ws");
        playerAnimator.SetTrigger("isWS_Q");

        ultiOnCD[1] = true;

        yield return new WaitForSeconds(ultisCD[1]);

        ultiOnCD[1] = false;
    }

    void UpdateCDText_NormalSkill(float nowUseWhat)
    {

    }
}