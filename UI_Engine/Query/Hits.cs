/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using BH.Engine.Reflection;
using BH.oM.Base.Attributes;
using BH.oM.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BH.Engine.UI
{
    public static partial class Query
    {
        /*************************************/
        /**** Public Methods              ****/
        /*************************************/

        [Description("Filters search items based on search criteria.")]
        [Input("items", "The list of search items to filter.")]
        [Input("search", "The search string to filter by.")]
        [Input("nbMax", "The maximum number of hits to return.")]
        [Input("hitsOnEmptySearch", "Whether to return hits when search is empty.")]
        [Output("hits", "The filtered list of search items.")]
        public static List<SearchItem> Hits(this List<SearchItem> items, string search, int nbMax = 20, bool hitsOnEmptySearch = false)
        {
            string text = search.Trim().ToLower();
            string[] parts = text.Split(' ');

            List<SearchItem> hits = new List<SearchItem>();
            if (hitsOnEmptySearch || text.Length > 0)
                hits = items.Select(x => new Tuple<SearchItem, double>(x, x.Weight * x.Weight(parts)))
                                    .Where(x => x.Item2 > 0)
                                    .OrderByDescending(x => x.Item2)
                                    .ThenBy(x => x.Item1.Text)
                                    .Take(nbMax)
                                    .Select(x => x.Item1)
                                    .ToList();
            return hits;
        }

        /*************************************/
    }
}








