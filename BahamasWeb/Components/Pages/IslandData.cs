    namespace DiscoverBahamas.components;    
        public class IslandsData
        {
            public static List<Island> Islands = new()
                {
                    new Island()
                    {
                        Name = "Nassau",
                        Description = "Home of the capital of the Bahamas",
                        Slug="nassau",
                        Image = "/images/nassau.jpg",
                        Region = "Central",
                        Capital = "New Providence",
                        Attractions = ["Explore the Art Scene","Break for the beach","Dive into underwater Gardens"],
                        Text = "Experience an island metropolis where the ease of the tropics meets the big city. Here, beautiful beaches are just the beginning. Venture beyond them and discover an island humming with history, art, nightlife, and culture."
                    },
                    new Island()
                    {
                        Name = "Eleuthera",
                        Slug="eleuthera",
                        Description = "Home of the famous Pink Sand Beaches",
                        Image = "/images/Eleuthera.jpg",
                        Region = "East",
                        Capital = "Governor's Harbour",
                        Attractions = ["Explore the pink sand beaches","Visit the glass bridge","Sail between Eleuthera and Harbour Island"],
                        Text = "Eleuthera, also known as the Island of freedom, is the longest island in the Bahamas. It is an island of contrasts, being a mile in some places and 110 miles in the other areas with beautiful sights to see."
                    },
                    new Island()
                    {
                        Name = "Cat Island",
                        Description = "Don't go out at night",
                        Slug="catisland",
                        Image = "/images/Cat_Island.jpg",
                        Region = "Central",
                    Capital = "Arthur’s Town",
                    Attractions = ["Crystal clear beaches","Local experience","Caring community"],
                    Text = "Cat Island is quiet and unassuming, but it has treasures to offer. Anchored by Mt. Alvernia, The Bahamas’ highest point, its untouched landscape is perfect for diving, kiteboarding, and meandering along miles of rolling hills, nature trails, and an eight-mile pink sand beach."
                    },
                    new Island()
                    {
                        Name = "Grand Bahama",
                        Description = "Home of Celebration Cay",
                        Slug="grandbahama",
                        Image = "/images/Grand_Bahama.jpg",
                        Region = "North",
                        Capital = "Freeport",
                        Attractions = ["BirdWatching","Dive into Owl's hole","Discover the Garden of the groves"],
                        Text = "Known to the world as the second-largest city in The Bahamas, Freeport, in Grand Bahama Island developed as a tropical playground for its visitors. Here, you can enjoy a glamorous holiday at an upscale resort, have a life-changing experience visiting cultural and historical sites, and experience the environs of ecological wonders."
                    },
                    new Island()
                    {
                        Name = "Abaco",
                        Description = "The Boating Capital of The Bahamas",
                        Slug="abaco",
                        Image = "/images/Abaco.jpg",
                        Region = "North",
                        Capital = "Marsh Harbour",
                        Attractions = ["Dive the Catacombs","Skip from Cay to Cay","Visit the Foundry"],
                        Text = "The Abacos island chain is a boating, fishing, and sailing paradise. But it’s not just the sea that attracts travellers from around the world. Those who prefer to explore by land will find charming colonial towns, championship golf courses, and countless hotels, restaurants, and bars."
                    },
                    new Island()
                    {
                        Name = "Exuma",
                        Description = "Home of the Swimming pigs",
                        Slug="exuma",
                        Image = "/images/Exuma.jpg",
                    Region = "South",
                    Capital = "George Town",
                    Attractions = ["Swim with pigs","Boat between the cays","Feed stingrays"],
                    Text = "The Exumas are renown for their sapphire-blue waters—waters so stunning, their brilliant colours are visible even from outer space. This chain of 365 islands is home to secluded footprint-free beaches, deserted cays, and ultra-exclusive resorts. Here, nature outnumbers man, coastlines remain flawless, and private islands play host to some of the world’s most famous stars—including a group of four-legged local celebrities."
                    },
                    new Island()
                    {
                        Name = "Long Island",
                        Description = "Beaches, Blue Holes & Breathtaking Cliffs",
                        Slug="longisland",
                        Image = "/images/long.jpg",
                        Region = "Central",
                        Capital = "Clarence Town",
                        Attractions = ["Go fishing for some tuna","Explore the historical ruins of the Conception Island National Park","View the annual Regatta"],
                        Text = "Brilliant coral reefs, pristine flats and serene beaches make Long Island a haven for fishing, diving, and boating. Boasting world-class bonefishing and thrilling encounters with sea life, this tranquil island offers a few inland surprises, including Dean’s Blue Hole, the third deepest blue hole in the world, and St. Mary's Roman Catholic Church, the oldest church in the country."
                    },
                    new Island()
                    {
                        Name = "Rum Cay",
                        Description = "The Island of Peaceful Seclusion",
                        Slug="rumcay",
                        Image = "/images/Rum_Cay.jpg",
                        Region = "Central",
                    Capital = "Port Nelson",
                    Attractions = ["Explore an underwater museum","Go surfing","Appreciate the Lucayan art history"],
                    Text = "Rum Cay is considered one of the best-kept secrets in The Bahamas–home to historical ruins, vivid coral reefs, miles of white sand beaches, and thrilling surf. Just offshore, abundant marine life attracts fishermen, divers, and snorkelers from all around."
                    },
                    new Island()
                    {
                        Name = "San Salvador",
                        Description = "A Small Island With Big History",
                        Slug="sansalvador",
                        Image = "/images/San_Salvador.jpg",
                        Region = "Central",
                        Capital = "Cockburn Town",
                        Attractions = ["Discover 50 Dive Sites","Sail across Snow Bay","Recline on Bay Beach"],
                        Text = "One of the smallest inhabited islands in The Bahamas, San Salvador is unique in the archipelago. Its sparkling inland lakes, various historic monuments, miles of secluded beaches and roughly 50 dive sites keep visitors well entertained."
                    },
                    new Island()
                    {
                        Name = "Crooked Island",
                        Description = "Islands of Unspoiled Beauty",
                        Slug="crookedisland",
                        Image = "/images/Crooked.jpg",
                        Region = "South",
                        Capital = "Colonel Hill",
                        Attractions = ["Fish on the fly","Sightsee down Turtle Sound","Join in the Harvest"],
                        Text = "Crooked Island remain almost as natural today as they were hundreds of years ago. Separated by a 500-square-mile lagoon known as the Bight of Acklins, both islands are a haven for boating, bonefishing, snorkeling, and diving."
                    },
                    new Island()
                    {
                        Name = "Andros",
                        Description = "The Big Yard",
                        Slug="andros",
                        Image = "/images/Andros.jpg",
                        Region = "West",
                        Capital = "Fresh Creek",
                        Attractions = ["Learn from an artisan","Stalk the flats","Beckon a Bahamian oriole"],
                        Text = "The largest island in The Bahamas, Andros remains virtually untouched. Vast and green, it holds countless adventures for lovers of the outdoors. World-class scuba diving, deep-sea and fly fishing, and going with the flow amid West Side National Park’s 1.5 million acres of kayak-friendly tidal flats and mangrove creeks – and that’s just the beginning. "
                    },
                    new Island()
                    {
                        Name = "Bimini",
                        Description = "The Islands of Legends",
                        Slug="bimini",
                        Image = "/images/Bimini.jpg",
                        Region = "North",
                        Capital = "Alice Town",
                        Attractions = ["Swim with sharks","Take a flight in a sea plane","go fishing"],
                        Text = "A place where Ernest Hemingway’s favourite seaside hideaway meets the Lost City of Atlantis, and pristine beaches lead to waters teeming with prized blue marlin. 50 miles from Florida’s eastern coast, Bimini exists in a world of its own."
                    },
                    new Island()
                    {
                        Name = "Inagua",
                        Description = "The Birdwatching Capital of The Bahamas",
                        Slug="inagua",
                        Image = "/images/Inagua.jpg",
                        Region = "South",
                        Capital = "Matthew Town",
                        Attractions = ["Go Birdwatching","Traverse Little Inagua","Go snook fishing"],
                        Text = "Inagua pristine and largely uninhabited, the southernmost island in The Bahamas. A paradise for bird watchers and ecotourists. Home to over 80,000 flamingos and 140 species of native and migratory birds, thanks to three National Parks."
                    },
                    new Island()
                    {
                        Name = "Berry Island",
                        Description = "Where Big Game Fishing is King",
                        Slug="berryisland",
                        Image = "/images/Berry.jpg",
                        Region = "Central",
                        Capital = "Bullocks Harbour",
                        Attractions = ["Match wits with a Bonefish","Dive to new depths","Dive into the reefs of the souther cays"],
                        Text = "Two things are required in The Berry Islands: a boat and a love of water. This cluster of cays totals no more than twelve square miles of landmass. They’re bordered by the Tongue of the Ocean, a deep underwater trench that draws in all sorts of marine life, making these waters some of the most bountiful in The Bahamas."
                    },
                new Island()
                {
                Name = "Mayaguana",
                Description = "A Pirate Stronghold Turned Prized Fishing Spot",
                Slug="mayaguana",
                Image = "/images/Mayaguana.jpg",
                Region = "South",
                Capital = "Abraham’s Bay",
                Attractions = ["Go hunting for Crabs","Enjoy the beaches of Mayaguana","Snorkel in the reefs"],
                Text = "People once again began migrating there from Turks and Caicos in the early 1800s. However, this remains the least developed of the Bahamian islands. If you want to get there, you’ll need to go by mail boat or bring a boat of your own."
                },
                new Island()
                {
                Name = "Ragged Island",
                Description = "Nature Undisturbed",
                Slug="raggedisland",
                Image = "/images/Ragged.jpg",
                Region = "South",
                Capital = "Duncan Town",
                Attractions = ["Sail between cays","Visit the memorial cross of Henry Norris Churton","Enjoy a bonfire on the shores of Hog Cay"],
                Text = "Quiet, serene, and hilly, Ragged Island isn’t nearly as rough as its name suggests. The island is a haven for avid fishermen, with its unparalleled flats ideal for bonefishing. It’s not uncommon to snag an abundance of grouper, snapper, barracuda, tuna, and kingfish during a one-day expedition on the water or meet a local boat builder while kicking around Duncan Town."
                },
                    
                new Island()
                {
                    Name = "St. George's Cay",
                    Description = "Home to Spanish Wells",
                    Slug="georgecay",
                    Image = "/images/George_Cay.jpg",
                    Region = "West",
                    Capital = "",
                    Attractions = ["Relaxing Atmosphere","Lobster Fishing Central","White Sand Beaches"],
                    Text = "It was once a last stop for Spanish treasure boats before undertaking the passage back to Europe. You can also access neighboring Russell Island by way of a three and a half mile long bridge."
                },
                };
                
        }

    
