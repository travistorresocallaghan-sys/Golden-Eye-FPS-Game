using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

namespace Ui
{
    public class ColorLerp : MonoBehaviour
    {
        [SerializeField] private List<Color> m_colors = new List<Color>();
        [SerializeField] private Image m_panel;
        [Space]
        [SerializeField] private float m_time;
        private int m_currentColorIndex = 0;
        private int m_targetColorIndex = 1;
        private float m_targetPoint;

        //////////////////
        // Update()
        // - Update color Lerp
        //////////////////
        private void Update()
        {
            m_targetPoint += Time.deltaTime / m_time;

            // Get Lerp color (from current color to next color)
            Color newColor = Color.Lerp(m_colors[m_currentColorIndex],
                m_colors[m_targetColorIndex], m_targetPoint);

            // Switch to next color if Lerp finished
            if (m_targetPoint >= 1f)
            {
                m_targetPoint = 0f;
                m_currentColorIndex = m_targetColorIndex;
                m_targetColorIndex++;
                if (m_targetColorIndex == m_colors.Count)
                    m_targetColorIndex = 0;
            }

            // Set color of panel to Lerp color
            m_panel.color = newColor;
        }
    }

}