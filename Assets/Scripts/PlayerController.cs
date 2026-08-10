using UnityEngine;

// PlayerController는 플레이어 캐릭터로서 Player 게임 오브젝트를 제어한다.
public class PlayerController : MonoBehaviour {
   public AudioClip deathClip; // 사망시 재생할 오디오 클립
   public float jumpForce = 700f; // 점프 힘

   private int jumpCount = 0; // 누적 점프 횟수
   private bool isGrounded = false; // 바닥에 닿았는지 나타냄
   private bool isDead = false; // 사망 상태

   private Rigidbody2D playerRigidbody; // 사용할 리지드바디 컴포넌트
   private Animator animator; // 사용할 애니메이터 컴포넌트
   private AudioSource playerAudio; // 사용할 오디오 소스 컴포넌트

   private void Start() {
       // 초기화
       playerRigidbody = GetComponent<Rigidbody2D>();
       animator = GetComponent<Animator>();
       playerAudio = GetComponent<AudioSource>();
   }

   private void Update() {
        if (isDead) {
            return; // 사망 상태이면 더 이상 입력 처리하지 않음
        }
       // 사용자 입력을 감지하고 점프하는 처리
       if(Input.GetMouseButtonDown(0) && jumpCount < 2) {
               jumpCount++;
               playerRigidbody.linearVelocity = Vector2.zero; // 점프 전 속도를 초기화
               playerRigidbody.AddForce(new Vector2(0, jumpForce)); // 점프 힘 적용
               playerAudio.Play(); // 점프 사운드 재생
       }
       else if (Input.GetMouseButtonUp(0) && playerRigidbody.linearVelocity.y > 0) {
              playerRigidbody.linearVelocity = playerRigidbody.linearVelocity * 0.5f; // 점프 중 마우스 버튼을 떼면 상승 속도를 절반으로 줄임
       }

        // 애니메이터에 바닥 접촉 여부 전달
        animator.SetBool("Grounded", isGrounded); 
   }

   private void Die() {
       // 사망 처리
        animator.SetTrigger("Die"); // 사망 애니메이션 재생

        playerAudio.clip = deathClip; // 사망 오디오 클립 설정
        playerAudio.Play(); // 사망 사운드 재생

        playerRigidbody.linearVelocity = Vector2.zero; // 사망 시 속도 초기화

        isDead = true;
        GameManager.instance.OnPlayerDead();
   }

   private void OnTriggerEnter2D(Collider2D other) {
       // 트리거 콜라이더를 가진 장애물과의 충돌을 감지
       if(other.tag == "Dead" && !isDead) {
           Die(); // 사망 처리
       }
   }

   private void OnCollisionEnter2D(Collision2D collision) {
        // 바닥에 닿았음을 감지하는 처리
        if (collision.contacts[0].normal.y > 0.7f)
        {
            isGrounded = true;
            jumpCount = 0;
        }
   }

   private void OnCollisionExit2D(Collision2D collision) {
       // 바닥에서 벗어났음을 감지하는 처리
       isGrounded = false;
   }
}