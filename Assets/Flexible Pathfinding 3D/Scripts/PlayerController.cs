namespace FlexiblePathfindingSystem3D
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using UnityEngine;
    using UnityEngine.AI;
    using UnityEngine.UIElements;

    public class PlayerController : MonoBehaviour
    {
        // this class serves as an example on how to use the custom pathfinding system
        // it should be replaced with more suitable controller for the project
        public enum MouseButton
        {
            LeftClick = 0,
            RightClick = 1,
            MiddleClick = 2
        }
        public MouseButton controlMouseButton = MouseButton.RightClick;
        public PhysicalStatsLogic physicalStats;
        public Camera mainCamera;
        public MouseDown mouseDown;
        public GameObject gameController;
        Animator animator;
        Rigidbody rigidBody;
        NavMeshAgent agent;
        CharacterSelection characterSelection;
        GameObject selectedCharacter;

        private bool walkingRequest = false;
        private bool runningRequest = false;

        // new: store target and whether we've already requested the path
        private Vector3 targetDestination;
        private bool pathRequested = false;

        private void Start()
        {
            characterSelection = gameController.GetComponent<CharacterSelection>();
            selectedCharacter = characterSelection.characters[characterSelection.currentCharacter];
            rigidBody = selectedCharacter.GetComponent<Rigidbody>();
            animator = selectedCharacter.GetComponent<Animator>();
            agent = selectedCharacter.GetComponent<NavMeshAgent>();
            

            if (physicalStats == null)
            {
                physicalStats = GetComponent<PhysicalStatsLogic>();
                if (physicalStats == null)
                {
                    Debug.LogWarning($"{gameObject.name} player controller is missing a PhysicalStatsLogic component.");
                }
            }
        }

        void Update()
        {
            //Check if character has changed
            characterSelection = gameController.GetComponent<CharacterSelection>();
            selectedCharacter = characterSelection.characters[characterSelection.currentCharacter];
            rigidBody = selectedCharacter.GetComponent<Rigidbody>();
            animator = selectedCharacter.GetComponent<Animator>();
            agent = selectedCharacter.GetComponent<NavMeshAgent>();


            NavMeshAgent agentRef = physicalStats != null ? physicalStats.GetAgent() : agent;

            // Set animation based on actual agent motion
            if (walkingRequest == true)
            {
                bool isAgentMoving = agentRef != null && agentRef.velocity.sqrMagnitude > 0.01f;
                animator.SetBool("Walking", isAgentMoving);
            }
            else if (runningRequest == true)
            {
                bool isAgentMoving = agentRef != null && agentRef.velocity.sqrMagnitude > 0.01f;
                animator.SetBool("Running", isAgentMoving);
            }

            if (walkingRequest || runningRequest)
            {
                // Raycast once to capture the clicked destination
                if (!pathRequested)
                {
                    
                    Ray raycastClick = mainCamera.ScreenPointToRay(Input.mousePosition);
                    if (Physics.Raycast(raycastClick, out var hitInfo))
                    {
                        Debug.Log("Player Controller: Requesting path to " + hitInfo.point + " mousepos: " + mouseDown.mousePos);
                        targetDestination = hitInfo.point;
                        NavLinkManager.Instance.RequestPath(physicalStats, targetDestination);
                        pathRequested = true;


                        if (agentRef != null)
                        {
                            agentRef.isStopped = false;
                        }
                    }
                }

                // Arrival detection
                if (agentRef != null && pathRequested)
                {
                    if (!agentRef.pathPending)
                    {
                        if (agentRef.remainingDistance <= agentRef.stoppingDistance)
                        {
                            // if the agent has no path or has come to a standstill, consider arrived
                            if (!agentRef.hasPath || agentRef.velocity.sqrMagnitude <= 0.01f)
                            {
                                if (walkingRequest == true)
                                {
                                    Debug.Log("Player Controller: Destination reached.");
                                    walkingRequest = false;
                                    pathRequested = false;

                                    // Stop the agent and clear its path to prevent further movement/overshoot
                                    agentRef.isStopped = true;
                                    agentRef.ResetPath();

                                    mouseDown.interactionTriggered = false;
                                    animator.SetBool("Walking", false);
                                }
                                else if (runningRequest == true)
                                {
                                    Debug.Log("Player Controller: Destination reached.");
                                    runningRequest = false;
                                    pathRequested = false;
                                    // Stop the agent and clear its path to prevent further movement/overshoot
                                    agentRef.isStopped = true;
                                    agentRef.ResetPath();
                                    animator.SetBool("Running", false);
                                    mouseDown.interactionTriggered = false;
                                }
                            }
                        }
                    }
                }
            }
        }



        public void GoHere()
        {
            walkingRequest = true;
            pathRequested = false;
            Destroy(GameObject.Find("Floor interaction buttons(Clone)"));
            mouseDown.interactionTriggered = false;
        }


        public void RunHere()
        {
            runningRequest = true;
            pathRequested = false;
            Destroy(GameObject.Find("Floor interaction buttons(Clone)"));
            mouseDown.interactionTriggered = false;
        }

    }
}