using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundPunch : StateMachineBehaviour
{

    public AudioClip sound;
    public float volume = 1f;
    public bool playOnEnter = true;
    public bool playOnExit = false;
    public bool playAfter = false;

    public float delay = 0.25f;
    private float timeSince = 0;   
    private bool isDelayed = false;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playOnEnter)
        {
            AudioSource.PlayClipAtPoint(sound, animator.gameObject.transform.position, volume);
        }

        timeSince = 0;
        isDelayed = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(playAfter && !isDelayed)
        {
            timeSince += Time.deltaTime;

            if(timeSince > delay)
            {
                AudioSource.PlayClipAtPoint(sound, animator.gameObject.transform.position, volume);
                isDelayed = true;
            }
        }
    }

    //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playOnExit)
        {
            AudioSource.PlayClipAtPoint(sound, animator.gameObject.transform.position, volume);
        }
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
