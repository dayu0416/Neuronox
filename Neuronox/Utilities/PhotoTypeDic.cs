using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Neuronox.Utilities
{
    public class PhotoTypeDic
    {
        /// <summary>
        /// Logo 圖片的 type
        /// </summary>
        public static Dictionary<int, string> LogoType = new Dictionary<int, string>()
        {
            {0, "淺色-白Logo [.png 164×63]"},
            {1, "深色-黑Logo [.png 164×63]"},
        };

        /// <summary>
        /// 原創文章 圖片的 type
        /// </summary>
        public static Dictionary<int, string> AtricleType = new Dictionary<int, string>()
        {
            {2, "原創文章主圖 [.jpg 662×588]"},
        };

        /// <summary>
        /// 案例分享 圖片的 type
        /// </summary>
        public static Dictionary<int, string> CaseType = new Dictionary<int, string>()
        {
            {3, "案例分享主圖 [.jpg 500×700]"},
        };

        /// <summary>
        /// 案例分享 圖片的 type
        /// </summary>
        public static Dictionary<int, string> ServiceType = new Dictionary<int, string>()
        {
            {4, "儀器(主圖) [.jpg 1024×683]"},
            {5, "儀器原理(配圖) [.jpg 800×534]"},
            {6, "儀器影片 [.mp4]"},
        };
    }
}