using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using MediaPortal.GUI.Library;
using Trailers.Providers;

namespace Trailers.PluginHandlers
{
    class ShowTimesHandler
    {
        public static bool GetCurrentMediaItem(out MediaItem currentMediaItem, out bool isDetailsView)
        {
            FileLog.Info("Getting selected movie information from ShowTimes.");

            // check if we're in details view; newer ShowTimes layouts only have a
            // hidden placeholder for control 24 and some skins omit it entirely
            GUIWindow window = GUIWindowManager.GetWindow(GUIWindowManager.ActiveWindow);
            GUIControl detailsSwitch = window == null ? null : window.GetControl(24);
            isDetailsView = detailsSwitch != null && detailsSwitch.IsVisible;

            // get title
            currentMediaItem = new MediaItem();

            // ShowTimes publishes the selected movie in #st_title for both the
            // facade and the details view; #selecteditem carries the day prefix
            string title = GUIPropertyManager.GetProperty("#st_title").Trim();
            if (string.IsNullOrEmpty(title))
                title = GUIPropertyManager.GetProperty("#selecteditem").Trim();
            currentMediaItem.Title = title;

            // clean the title
            currentMediaItem.Title = currentMediaItem.Title.Replace("3D", string.Empty).Trim();

            // get year
            DateTime releaseDate;
            var strReleaseDate = GUIPropertyManager.GetProperty("#st_releasedate").Trim();
            if (DateTime.TryParse(strReleaseDate, out releaseDate))
            {
                // get the year component
                currentMediaItem.Year = releaseDate.Year;
            }

            // get IMDb ID
            string imdbid = GUIPropertyManager.GetProperty("#st_imdb").Trim();
            if (Regex.IsMatch(imdbid, @"^tt[0-9]{7,9}$"))
                currentMediaItem.IMDb = imdbid;

            // get TMDb ID
            int iTMDbID;
            if (int.TryParse(GUIPropertyManager.GetProperty("#st_tmdb").Trim(), out iTMDbID))
                currentMediaItem.TMDb = iTMDbID.ToString();

            // get poster
            currentMediaItem.Poster = GUIPropertyManager.GetProperty("#st_poster").Trim();

            // get overview
            currentMediaItem.Plot = GUIPropertyManager.GetProperty("#st_plot").Trim();

            return true;
        }
    }
}
