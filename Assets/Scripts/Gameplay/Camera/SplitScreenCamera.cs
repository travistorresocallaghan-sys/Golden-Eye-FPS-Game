//using System;
//using UnityEngine;
//using UnityEngine.InputSystem;

/////////////////////////////
//// SplitScreenCamera.cs
//// 7/25/26
//// Travis Torres-O'Callaghan
/////////////////////////////

//// SplitScreenCamera is responsible for displaying a
//// splitscreen/fullscreen view depending on plr count
//public class SplitScreenCamera : MonoBehaviour
//{
//    [SerializeField] private Camera m_camera;
//    //[SerializeField] private int m_playerIndex;
//    [SerializeField] private int m_playerCount;

//    private void Awake()
//    {
//        PlayerInputManager.instance.onPlayerJoined += UpdateSplitScreen;
//        PlayerInputManager.instance.onPlayerLeft += UpdateSplitScreen;
//    }

//    ////////////////////////////////////////
//    // OnPlayerJoined()
//    // - Set player count + player index, then configure camera
//    ////////////////////////////////////////
//    private void UpdateSplitScreen(PlayerInput input)
//    {
//        m_playerCount = PlayerInput.all.Count;
//        //m_playerIndex = GetComponentInParent<PlayerInput>().playerIndex;

//        ConfigureCamera();
//    }

//    ////////////////////////////////////////
//    // ConfigureCamera()
//    // - Configure camera based on current number of players
//    ////////////////////////////////////////
//    private void ConfigureCamera()
//    {
//        // Get index of this player
//        int plrIndex = GetComponentInParent<PlayerInput>().playerIndex;
//;
//        switch (m_playerCount)
//        {
//            // If 1 player, make game full screen.
//            case 1:
//                m_camera.rect = new(0, 0, 1, 1);
//                return;
//            case 2:
//            // If 2 player, put plr 1 on left and plr 2 on right.
//                m_camera.rect = new(plrIndex == 0 ? 0 : 0.5f, 0, 0.5f, 1);
//                return;
//            case 3:
//                // If 3 player, split 1 and 2 on top, and strecth 3 on bottom.
//                m_camera.rect = 
//                    new(plrIndex == 0 ? 0 : (plrIndex == 1 ? 0.5f : 0),
//                    plrIndex < 2 ? 0.5f : 0,
//                    plrIndex < 2 ? 0.5f : 1,
//                    0.5f);
//                return;
//            case 4:
//                // If 4 player, split screen into even quadrants.
//                m_camera.rect = new((plrIndex % 2) * 0.5f, (plrIndex < 2) ? 0f : 0.5f, 0.5f, 0.5f);
//                return;
//        }   

//    }
//}
