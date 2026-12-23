using System.Collections.Generic;

namespace WideOceanBigJacketAccess
{
    // Every description in the mod, written from the game's own pictures. Places tell what stays
    // put; who and what can be used right now is the scanner's job.
    internal static class DescriptionText
    {
        private static string Get(Dictionary<string, string> from, string key) { return key != null && from.TryGetValue(key, out string s) ? s : null; }

        // ---- Chapter cards ----

        public static string Chapter(string picture) { return Get(Chapters, picture); }

        // By a part of the picture's name, as the game numbers and spells them.
        private static readonly Dictionary<string, string> Chapters = new Dictionary<string, string>
        {
            { "1 parked", "A dark card. An open red car stands under two towering pines, with two heads showing dark above the back seat." },
            { "2 first time", "A big metal bear safe on short legs stands in the grass. Two pairs of shoes point towards it from the edge of the picture." },
            { "3 the perfect bush", "Mord's head in profile. A dashed line runs from her eye to one round, leafy bush between the tree trunks." },
            { "4 camp host alan", "Alan in profile between two trees. He's bald on top, with round glasses and dark hair around the back." },
            { "5 glowbones", "A cardboard storage box with camping stuff and branches sticking out of the top, in front of a big half sun." },
            { "6 mean teans", "A boardwalk with a railing, and steps leading down a dark hillside under streaky red clouds." },
            { "7 cheer-a-dote", "A round view through binoculars, full of red trees, in the middle of a dark field." },
            { "8 hot stuff", "Two hot dogs on a forked stick over the flames, and a grinning skull at the edge of the fire." },
            { "9 boy talk", "Brad and, much smaller, Ben, walking under huge tree trunks with bundles of firewood in their arms." },
            { "10 rats in the sink", "A beer bottle with a lit match standing on top, throwing a long shadow." },
            { "11 red light", "A cone of light cuts through the dark and turns the woods red." },
            { "12 wide ocean big jacket", "Two small heads seen from behind, in front of a huge sea under a full moon." },
            { "13 growing up", "Cloanne in the dark, with a cigarette, blowing smoke up into the night." },
            { "14 big ben", "A steaming red mug among spiky shadows." },
            { "15 childless crow", "A high red cliff with a fence along the top, a pale trail winding up, and one bare, dead tree." },
            { "16 first time2", "Two round heads close together, face to face: Ben and Mord. Above them floats one tiny heart." },
            { "17 ambrosia creek", "Woods all in red, with a winding creek that mirrors the trees." },
            { "18 the birdwatcher's bride", "The cover of a paperback, The Bird Watcher's Bride: a long-haired man with binoculars, and a woman beside him." },
            { "19 brad", "Brad in front of the sun, with a plastic skeleton lying across his arms." },
            { "20 the stick holder", "Two hands holding up a forked stick." },
            { "D_1", "A person in a wide hat, with a bucket, standing at a notice board." },
            { "D_2", "A bald man in round glasses, peeking over a table. A pickup truck stands behind." },
            { "D_3", "A phone sticking out of the sand." },
            { "D_4", "Two people beside a golf cart, one bald and one in a wide hat." },
        };

        // ---- Places ----

        public static string Place(string scene) { return Get(Places, scene); }

        public static string PlaceName(string scene)
        {
            if (string.IsNullOrEmpty(scene)) return null;
            int cut = scene.IndexOf('_');
            switch (cut < 0 ? scene : scene.Substring(0, cut))
            {
                case "Entrance": return "Campground entrance";
                case "Campsite": return "The campsite";
                case "Bathroom": return "By the toilet block";
                case "RV": return "The camp host's site";
                case "Boardwalk": return "The boardwalk trail";
                case "Canyon": return "The canyon";
                case "Beach": return "The beach";
                case "Creek": return "Ambrosia Creek";
                case "InCart": return "In the golf cart";
                default: return null;
            }
        }

        private static readonly Dictionary<string, string> Places = new Dictionary<string, string>
        {
            { "Entrance_CheckIn", "A road through tall redwoods, under a pale green sky. You sit in an open red car, parked near a small wooden check-in booth and a notice board with a little roof." },
            { "Campsite_Firstvisit", "You are Mord. The campsite is a sandy clearing among redwoods and big round boulders, in warm yellow light. There's a rust-red bear safe, a picnic table, a round iron fire pit and a huge leafy bush. The red car is parked at the edge." },
            { "Bathroom_BenAndMordPee", "You are Mord, in a swimsuit, with a rolled towel under one arm. The toilet block is a long, low brown building with a strip of high windows. Orange plank screens hide its green doors. Around it are redwoods, dry grass and round, leafy bushes." },
            { "RV_UncleGetWood", "You are Brad, at the camp host's place. There's a long, pale trailer with a green awning, a picnic table with a radio on it, and washing on a line, among it a striped cloth like a flag. Beside the trailer stand a canopy with split firewood and a yellow golf cart." },
            { "Campsite_Unpack", "You are Brad, with a bundle of firewood under one arm. The campsite is still nearly empty. There's only the picnic table, the fire pit, the bear safe, and the red car with its trunk open, full of stuff." },
            { "Boardwalk_MeanTeens", "You are Mord and Ben, side by side, dressed for swimming. A path runs along a hillside under redwoods. Lower down it turns into log steps, then a long boardwalk with wooden railings that ends in a lookout above the sand." },
            { "Canyon_BirdWatching", "You are Cloanne, in a red baseball cap, with binoculars in one hand. A dusty path climbs a dry canyon of gray, brown and purple boulders, past cactuses and trees with peeling red bark." },
            { "Campsite_Dinner", "You are Mord, inside the tent. Outside it's dusk, with a yellow sky and everything else in purple. Folding chairs stand around the lit fire, and the picnic table is loaded with food." },
            { "RV_BenAndUncleGetWood", "You are Ben, at the camp host's place at dusk. Black trees stand against a yellow sky, and the trailer, the canopy and the road are all purple." },
            { "Campsite_Campfire", "It's night. Four people sit close around the campfire, in folding chairs." },
            { "Entrance_CheckTheBoard_Demo", "The campground entrance, with a road between tall redwoods, a small wooden check-in booth, and a notice board covered in papers. Meryl, the ranger, stands at the board in her wide-brimmed hat, reading what's pinned to it." },
            { "RV_MeetUpWithAlan_Demo", "You are Meryl, with a gray bucket in one hand, at the camp host's place. There's a long, pale trailer with a green awning, a picnic table, washing on a line, a canopy with firewood, and a scarecrow. Behind it all is the blue of the sea." },
            { "InCart_ToBeach", "You ride in the front of the golf cart. Meryl sits beside Alan, who drives. Boulders and trees slide past." },
            { "Beach_PickingUpTrash_Demo", "You are Meryl, with a gray bucket. Around you are pale sand and long grass between white birch trees, with bleached driftwood here and there. Beyond it lies the open beach, with dark cliffs and a green sea. Litter lies about." },
            { "InCart_ToCampsite", "The golf cart, seen from the side. Alan drives, Meryl sits next to him, and the woods slide past." },
            { "Campsite_Checking_Demo", "You are Meryl and Alan, side by side. The campsite is empty, a sandy clearing among redwoods and boulders, with a fire pit, a picnic table and a rust-red bear safe." },
            { "InCart_ToEntrance", "The golf cart, seen from far away, small on a road below a big, pale rock. Alan sits at the wheel." },
            { "Entrance_Ending_Demo", "You are Meryl, back at the campground entrance in soft, late light. A path leads to the notice board." },
            { "Boardwalk_LateAtNight", "You are Mord and Ben, side by side. It's pitch dark. All you can see is what the red beam of Ben's flashlight falls on, a patch of path and black tree trunks. Mord is wrapped in a jacket that's far too big. It's the same trail as by day, a path, then log steps, then the boardwalk." },
            { "Beach_KidsAtTheBeach", "You are Mord and Ben. A dark blue night, thick with stars. Big boulders and white birches stand at the edge of the sand, and beyond them lies the open beach, with the black sea and pale lines of surf. Mord wears a big dark jacket with pale, puffy sleeves that hangs down over her hips. Ben's flashlight throws a wide red circle on the ground." },
            { "Campsite_LateNight", "You are Cloanne. It's deep night, and everything is dark blue. In the middle of the campsite the fire still glows, and lights up a small ring of empty chairs. Mord sits in one of them, alone." },
            { "Campsite_Morning", "You are Ben, in a blue long-sleeved shirt. It's early morning, cold and blue. Four empty chairs stand around the cold fire pit. The red car, the bear safe and the picnic table are where they were." },
            { "Canyon_TheFight", "You are Cloanne and Brad, side by side. Cloanne wears a red long-sleeved top and black shorts, and Brad a green sleeveless shirt. The canyon lies in glaring yellow light, with a dusty path between big, pale boulders, dry grass and trees with peeling red bark." },
            { "Campsite_Kiss", "You are Mord. It's late morning at the campsite, under a pale green sky. The fire is out and the chairs stand empty. The red car is still parked at the edge." },
            { "Campsite_AuntInTent", "You are Cloanne, lying in the tent. Everything is green from the light through the cloth. Sleeping bags lie all around, and a turquoise backpack stands by the wall." },
            { "Campsite_Pack", "You are Brad. The light is warm and yellow, and the campsite is almost cleared. The chairs are gone. The sea-green tent still stands, and the red car waits with its trunk open." },
            { "Campsite_TheStick", "You are Mord, up on the picnic table, holding the perfect stick over your head with both hands. The evening sky is golden. The campsite is empty now, with no tent and no chairs. Ben, Brad and Cloanne stand scattered around it." },
            { "Creek_FindTheStick", "You are Mord and Ben, side by side, Mord in a sea-green top and Ben in a blue shirt. A sandy path runs between two banks under white birches, with bright yellow-green leaves. Here and there lie big, round boulders." },
        };

        // ---- What to do ----

        public static string Hint(string scene) { return Controls.F(Get(Hints, scene)); }

        private static readonly Dictionary<string, string> Hints = new Dictionary<string, string>
        {
            { "Entrance_CheckIn", "You wait in the car. Look around with {look}, and press {interact} to talk." },
            { "Campsite_Firstvisit", "Talk to everyone: Brad, Ben and Cloanne." },
            { "Bathroom_BenAndMordPee", "Mord has to pee. Try the bushes and the toilet doors." },
            { "RV_UncleGetWood", "Brad needs firewood. Talk to the man in the chair, then take a bundle." },
            { "Campsite_Unpack", "Unpack the car. Drop the wood, then carry things to their places and talk to Cloanne in between. Where Glowbones goes is up to you." },
            { "Boardwalk_MeanTeens", "Follow the path down to the boardwalk. Some teenagers are in the way." },
            { "Canyon_BirdWatching", "With nothing in reach, {interact} raises your binoculars, to look for birds. When you've seen enough, go up the path to the kids: that ends the chapter." },
            { "Campsite_Dinner", "Leave the tent and talk to everyone. Then take hot dogs from the table, as many as you like, and cook them on the fire." },
            { "RV_BenAndUncleGetWood", "Ben helps Brad fetch wood. Talking to Brad moves the story on; the sleeping man is optional." },
            { "Campsite_Campfire", "Listen to everyone around the fire. {look} look at the next person, and {interact} talks." },
            { "Entrance_CheckTheBoard_Demo", "Read the notes on the board: {look} pick a note, and {interact} reads it." },
            { "RV_MeetUpWithAlan_Demo", "Talk to Alan, then get in the golf cart." },
            { "InCart_ToBeach", "{look} look at Meryl or Alan, and {interact} chats." },
            { "Beach_PickingUpTrash_Demo", "Talk to the teenagers and to Alan, who search for a lost phone. You can pick up litter, too. In the end, the golf cart leaves the beach." },
            { "InCart_ToCampsite", "{look} look at Meryl or Alan, and {interact} chats." },
            { "Campsite_Checking_Demo", "Check what the last campers left behind: the crackers, the fire pit, the picnic bench and the tent stake. The golf cart ends the chapter." },
            { "Entrance_Ending_Demo", "Talk to Alan at the notice board." },
            { "Boardwalk_LateAtNight", "Follow the trail down to the beach, as you did by day." },
            { "Beach_KidsAtTheBeach", "Find out who is talking on the sand, then look for a cute spot to sit. After that you are Mord: talk to Ben. With nothing in reach, {interact} does a cartwheel." },
            { "Campsite_LateNight", "Talk to Mord by the fire. Cloanne can fetch her cigarettes from the picnic table, too." },
            { "Campsite_Morning", "Ben makes the fire; keep trying until it burns. Then you go on as Cloanne, Mord and Brad, one after the other: talk to everyone each time." },
            { "Canyon_TheFight", "Keep walking along the trail. When one of them stands alone, go over and talk." },
            { "Campsite_Kiss", "Talk to Ben. Then meet him at the picnic table." },
            { "Creek_FindTheStick", "Walk on under the birches, to the perfect stick." },
            { "Campsite_AuntInTent", "Look around the tent with {look}. {interact} reads from Cloanne's book." },
            { "Campsite_Pack", "Carry everything to the car: the box from the picnic table, Glowbones, and last the tent. Cloanne is lying in it, so talk to her first." },
            { "Campsite_TheStick", "Walk off the table, and give the stick to somebody. Whoever gets it is who you play next. In the end the stick goes into the fire pit, and you leave in the car." },
        };

        // ---- People, by the name of their drawn portrait ----

        public static string Person(string portrait) { return Get(People, portrait); }

        private static readonly Dictionary<string, string> People = new Dictionary<string, string>
        {
            { "mord_1", "Mord, drawn in white lines on black, like every face in the talk. She has a round head with a big bun on top, thick eyebrows and a flat, serious mouth. Out in the woods she's small and skinny, with black hair." },
            { "ben_1", "Ben has a small round head with a bowl cut, big ears and huge round glasses. He's small and skinny, with sandy hair." },
            { "brad_1", "Brad has a long, square face, floppy hair parted in the middle, and a flat mouth. He's tall and slim, with dark hair." },
            { "cloanne_1", "Cloanne, seen from the side. She has thick, dark, wavy hair with bangs, tied low at the back." },
            { "camp_host", "Alan, the camp host, is a big man, bald on top, in round glasses and a bright yellow polo shirt." },
            { "ranger", "Meryl, the ranger, is an older woman with gray hair, a lined face, square glasses and a small smile under a wide-brimmed hat." },
            { "Esher", "A teenager with long hair, big round glasses and half a smile." },
            { "Nona", "A teenager with thick, straight bangs, a great cloud of hair, and a bored look." },
            { "meanteen3", "A teenager whose hood is pulled so tight that only the face shows, with diamond-shaped glasses. The strings hang down." },
            { "meanteen1", "A teenager with chin-length wavy hair, closed eyes and a smirk." },
            { "meanteen2", "A teenager with long hair that hangs over the eyes, and a small, open smile." },
            { "meanteen4", "A teenager with flat-top hair, a square jaw and a big grin." },
            { "father", "A dad in a sun hat, with a big beard and a toothy smile." },
        };

        // ---- Things ----

        // "about" is the label or the scenery name; a scene of its own can say more.
        // By the game's own label or the name the mod gives it; a text for this scene comes first.
        public static string Thing(string about, string scene, string name = null)
        {
            Dictionary<string, string> all = _things ?? (_things = new Dictionary<string, string>(Things, System.StringComparer.OrdinalIgnoreCase));
            foreach (string key in new[] { scene + "|" + about, scene + "|" + name, about, name })
                if (key != null && all.TryGetValue(key, out string text)) return text;
            return null;
        }
        private static Dictionary<string, string> _things;

        private static readonly Dictionary<string, string> Things = new Dictionary<string, string>
        {
            { "Bear safe", "A big, rust-red metal box on short legs, with two doors and a heavy latch, to keep food away from bears. Pebbles lie on its top." },
            { "Picnic table", "A brown wooden picnic table with a bench on each side, on bent metal legs." },
            { "Fire pit", "A low, round, black iron ring, with a grill hinged to its side." },
            { "Chopping stump", "A dark tree stump, cut flat, for chopping wood on." },
            { "Red car", "A long, boxy, bright red open car, with white panels around its tail lights. Its license plate says BRZITTRZ." },
            { "Tent", "A big, sea-green cabin tent with an outside frame, two doors side by side, and a small window in each." },
            { "Big bush", "A huge, round bush, thick with leaves in green, brown and red." },
            { "Toilet block", "A long, low, dark brown building with a strip of windows high up, just under the roof." },
            { "Camp host's trailer", "A long, pale camping trailer with a green awning, wooden steps to the door, and a hanging plant." },
            { "Canopy with firewood", "A pale canopy on thin white legs. Split logs are heaped up underneath." },
            { "Clothes line", "A clothesline between two trees. On it hang a cloth striped red and white like a flag, a yellow shirt and a green towel." },
            { "Golf cart", "A small yellow golf cart with a flat roof, two rows of seats and a black steering wheel." },
            { "Check-in booth", "A small, dark brown wooden booth with a pale trimmed roof, big windows, and pink vines growing up the front." },
            { "Notice board", "A cork board on two posts, under its own little slatted roof, covered with papers." },
            { "Cute spot", "A flat bit of sandy ground at the edge of the clearing." },
            { "Mean teens", "Five teenagers on the lookout at the end of the boardwalk. Two lean on the railing, one sits on it, one sits on the boards, and one stands in a huge black hoodie." },
            { "Mord & Ben", "Mord and Ben, lying flat on their backs in the middle of the path, in swimsuits." },
            { "Hot dogs", "Packs of hot dogs on the picnic table, one labeled Vegs, among cans, bowls, paper towels and long wire skewers." },
            { "More dogs", "The table still has more hot dogs than anyone could eat." },
            { "Cook the dogs", "The fire, burning high in its iron ring." },
            { "Giant sleeping man", "Alan, asleep in a folding chair by the picnic table, arms hanging down." },
            { "Wood guy", "Alan, the camp host, sits in a folding chair. He's a big, bald man in round blue glasses, a bright yellow polo shirt and gray shorts." },
            { "Grab a bundle", "Split firewood, tied up in bundles, under the canopy." },
            { "One flip flop", "A single dark green flip-flop, sole down in the sand." },
            { "Relieved teens", "The teenagers, together again, around the phone that was lost." },
            { "Tall teen", "A tall, slim teenager with red flat-top hair, a white tank top and long blue pants." },
            { "Flustered teen", "A teenager wrapped in a huge black hoodie with the hood up, above torn green jeans." },
            { "Suspicious teen", "A teenager with chin-length dark red hair, black-rimmed glasses and a bright green top." },
            { "Cart on out", "The yellow golf cart, waiting where the sand meets the trees." },
            { "Box of crackers", "A pale blue box with a big cracker full of seeds on the front, left standing on top of the bear safe." },
            { "Listen in", "Two people lie on the sand by the boulders, propped up on their elbows, just inside the red light." },
            { "Beach_KidsAtTheBeach|Cute spot", "An open stretch of sand with grass around it, and a clear view of the sea." },
            { "Beach_KidsAtTheBeach|Ben", "Ben sits on the sand with his knees up. The big flashlight lies next to him and colors the ground red." },
            { "Grab smokes", "A pack of cigarettes and a lighter on the picnic table, next to a big water bottle." },
            { "Start fire", "The black iron fire pit, cold, with burnt wood in it." },
            { "Ok, let's try again", "One thin thread of smoke rises from the fire pit." },
            { "You've got this Ben", "Thick smoke pours out of the fire pit, but there are no flames yet." },
            { "Grab breakfast", "A black pan on the picnic table, among plates, bowls, a green coffee pot and a big water bottle." },
            { "Campsite_Kiss|Ben", "Ben, in his blue shirt, sitting on his heels by the chopping stump. After that he waits on the bench of the picnic table." },
            { "The perfect stick", "A long stick with a fork at the top, leaning upright against a gray rock. Pale rays of light fall on it." },
            { "The bird watcher's bride", "Cloanne's paperback, with a pink cover. She holds it close to her face." },
            { "Stuff to pack", "A box on the picnic table, full of food and kitchen things." },
            { "Pack stuff", "The open trunk of the red car, with a rolled-up blue mat in it." },
            { "Grab glowbones", "Glowbones, the bright green plastic skeleton, leaning back between two stones by the big bush, legs up." },
            { "Pack glowbones", "The open trunk of the red car." },
            { "Campsite_Pack|Mord", "Mord stands on the picnic table and holds a forked stick high in the air. Ben sits beside her on the table, and Cloanne stands in front with a blue bottle." },
            { "Give the stick to Ben?", "Ben, in his blue shirt and round glasses." },
            { "Give the stick to Brad?", "Brad, in his green sleeveless shirt." },
            { "Give the stick to Cloanne?", "Cloanne, in a green T-shirt, with her red top tied around her waist." },
            { "Put the stick in the pit", "The black iron fire pit, cold." },
            { "It's time to go home", "The red car, where the others wait. One of them sits up on the back of it." },
            { "Baggie of pickles", "A clear little plastic bag, twisted shut, with something yellow-green inside." },
            { "Beer bottle", "A brown glass bottle with a sea-green label." },
            { "Crushed water bottle", "A clear blue plastic bottle, crumpled in the middle, with its cap still on." },
            { "Empty bag of \"cha-chips\"", "A crumpled chip bag, yellow and orange with a splash of blue." },
            { "Horse culture magazine", "A curled-up magazine. On the cover, somebody with short dark hair grins and hugs the head of a dark brown horse." },
            { "Soiled towel", "A pink towel, bunched up in a heap, with a brown stain at one end." },
            { "A small length of neon line", "A thin, bright yellow-green cord, lying in loose loops on the grass." },
            { "Firepit", "A low, round, black iron ring full of ash, with a grill hinged to its side." },
            { "Get in the cart", "The front of the yellow golf cart, with one round headlight and fat black tires." },
            { "Picnic bench", "A brown wooden picnic table with a bench on each side, on bent metal legs." },
            { "Plastic grocery bag", "A crumpled, pale plastic bag, lying on the ground." },
            { "Tent stake", "A thin metal peg with a hooked end, lying on the ground." },
            { "Banana peel", "A yellow banana peel with brown spots and a tiny green sticker, spread out on the road." },
            { "Hop in the cart", "The yellow golf cart, open at the sides, with thick black tires." },
            { "Used chili can", "An open tin can on its side, green with a brown pepper shape on the label, and its lid bent back." },
            { "Flat patch of ground", "An open, level patch of bare, sandy ground at the edge of the clearing." },
            { "Stick", "A plain brown stick, half hidden in a tuft of long yellow grass." },
            { "Don't think just pee", "A round bush, as tall as a person, thick with leaves in green, brown and red. It stands on its own in the grass." },
            { "Gonna pee here", "A round bush, as tall as a person, thick with leaves in green, brown and red. A tree trunk stands right beside it." },
            { "Pee in this bush", "A round bush, as tall as a person, thick with leaves in green, brown and red. It grows between two tree trunks, close to the toilet block." },
            { "Give up and use the toilet, east door", "A dark green door in the yellow end wall of the toilet block." },
            { "Give up and use the toilet, west door", "A dark green door in the yellow end wall of the toilet block." },
            { "Ranger", "Meryl, the ranger, in a wide straw hat, a green T-shirt, khaki shorts and long socks, writing on a notepad." },
            { "Alan", "Alan, the camp host. He's a big, bald man in round glasses, a bright yellow polo shirt, gray shorts, long socks and brown shoes." },
            { "Drop the bundle", "The empty ground beside the black iron fire pit." },
            { "Grab beer", "A white cooler with a blue lid, next to the bear safe." },
            { "Grab stuff", "The open trunk of the red car, packed full, with a box of food on one side and a bright green plastic skeleton on the other." },
            { "Grab tent", "The open trunk of the red car, packed full. The tent lies at the front, in a green bag with handles." },
            { "Campsite_Unpack|Grab glowbones", "The open trunk of the red car. Glowbones, the bright green plastic skeleton, is the last thing in it." },
            { "Pop a squat", "A low, bright green folding chair, next to the fire." },
            { "Set stuff on table", "The brown wooden picnic table, with a big striped watermelon and a paper bag on it." },
            { "Set up tent", "A dark groundsheet, spread out flat on the sandy ground." },
            { "Weird drain", "A wide, round pipe of ribbed metal, sticking out of the side of the dune among the grass." },
            { "Voices on the sand", "Big, dark boulders on the sand." },
            { "Down to the beach", "The dark slope that goes down to the sand." },
            { "Campsite_Firstvisit|Brad", "Brad, tall and slim with short dark hair, in a cream T-shirt, mint green pants and orange sneakers." },
            { "Campsite_Unpack|Brad", "Brad, tall and slim with short dark hair, in a cream T-shirt, mint green pants and orange sneakers." },
            { "Campsite_Firstvisit|Cloanne", "Cloanne, with long dark hair and a bangs, in a cream sleeveless top with a red collar, high-waisted teal pants, and black and white sandals." },
            { "Campsite_Unpack|Cloanne", "Cloanne, with long dark hair and a bangs, in a cream sleeveless top with a red collar, high-waisted teal pants, and black and white sandals." },
            { "Campsite_Firstvisit|Ben", "Ben, small and skinny, with sandy hair and big round glasses, in an orange T-shirt with a blue stripe across the chest and gray shorts." },
            { "Campsite_Dinner|Ben", "Ben, small and skinny, with sandy hair and big round glasses, in an orange T-shirt with a blue stripe across the chest and gray shorts. He sits in a green folding chair by the fire." },
            { "Campsite_Dinner|Brad", "Brad, tall and slim with dark hair, in a dark vest over a pale shirt, pale pants and red sneakers, with a can of beer in one hand." },
            { "Campsite_Dinner|Cloanne", "Cloanne, in an orange sweater and long pants, sitting on the end of the picnic table's bench with a book, and a cigarette that sends up a long thread of smoke." },
            { "Campsite_LateNight|Mord", "Mord, small and skinny with her dark hair in a bun, in a gray tank top and pink shorts, hunched forward in a green folding chair by the last of the fire." },
            { "Campsite_Morning|Ben", "Ben, with sandy hair and big round glasses, in a blue long-sleeved shirt and dark red pants, sitting in a green folding chair by the fire." },
            { "Campsite_Morning|Mord", "Mord, with her black hair in a bun, sitting in the bright green folding chair next to Ben, with a drink can on the ground beside her." },
            { "Campsite_Morning|Cloanne", "Cloanne, with long, dark, wavy hair, in an orange sweater, blue jeans, and black and white sandals." },
            { "Campsite_Pack|Cloanne", "Cloanne, in a green T-shirt and black shorts, with her red top tied around her waist, standing by the tent with a blue bottle in her hand." },
            { "Pack tent", "First the big, sea-green cabin tent. After that, the open trunk of the red car." },
            { "RV_BenAndUncleGetWood|Brad", "Brad, tall and slim with dark hair, in a dark vest over a pale shirt, pale pants and red sneakers, standing by the firewood with one hand on his hip." },
            { "Canyon_TheFight|Brad", "Brad, in a green sleeveless shirt, black shorts and long white socks, with his hands on his hips." },
            { "Canyon_TheFight|Cloanne", "Cloanne, in black shorts and brown walking boots, with her long hair tied back and a blue water bottle in her hand." },
            { "Further along the trail", "The pale, sandy trail, winding on between the rocks." },
            { "Really?", "The person you offered the stick to, standing right in front of you." },
            { "Time to look at some fern fossils", "The dark brown check-in booth, with its pale trim and big windows." },
            { "Entrance_CheckIn|Cloanne", "Cloanne, standing by the notice board next to a gray drop box, hands clasped in front of her. She has long dark hair, a cream sleeveless top with a red collar, high-waisted teal pants and black and white sandals." },
            { "Bathroom_BenAndMordPee|Really?", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|Really really??", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|Isn't this the boys bathroom?", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|Who cares?", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|But Ben might hear you pee...", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|Well he has to one day", "A dark green door with a metal vent, in the end wall of the toilet block." },
            { "Bathroom_BenAndMordPee|Ok, i'm going in", "A dark green door with a metal vent, in the end wall of the toilet block." },
        };

        // ---- What somebody does while you look at them, in the scenes where you sit still ----

        public static string Pose(string scene, string key) { return Get(Poses, scene + "|" + key); }

        private static readonly Dictionary<string, string> Poses = new Dictionary<string, string>
        {
            { "InCart_ToBeach|PlayerInCartParent/AM_InCart_Prefab/Meryl/Meryl-POI", "Meryl looks ahead from under the brim of her hat, hands in her lap." },
            { "InCart_ToBeach|PlayerInCartParent/AM_InCart_Prefab/Alan/Alan-POI", "Alan sits up straight at the wheel, his face quite still." },
            { "InCart_ToCampsite|PlayerInCartParent/AM_InCart_Prefab/Meryl/Meryl-POI", "Meryl sits on the far side of the cart, half hidden behind Alan." },
            { "InCart_ToCampsite|PlayerInCartParent/AM_InCart_Prefab/Alan/Alan-POI", "Alan drives, one big arm stretched to the wheel." },
            { "InCart_ToEntrance|PlayerInCartParent/AM_InCart_Prefab/Alan/Alan-POI", "The cart rolls along the road, tiny under the pale rock." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/Ranger/RangerPOI", "Meryl, seen from the front, with the check-in booth behind her. She's an older woman with a lined face and square glasses, in a dark green shirt and a wide-brimmed hat." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/Rattlesnakes-BoardPoint", "A tall red warning sign." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/Map-BoardPoint", "A big map drawn in thick green lines, with loops of trail and a little lake." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/TornPaper-BoardPoint", "A small, crooked scrap of green paper, pinned near the bottom." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/FireWarning-BoardPoint", "A yellow sign with a spiky black fire on it, under a black bar." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/OrangeFlyer-BoardPoint", "An orange flyer with a pale banner across it." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/Doily-BoardPoint", "A pale blue note with a green, zigzag edge along the top." },
            { "Entrance_CheckTheBoard_Demo|lookingattheboard/Pawprint-BoardPoint", "A poster with one big, dark paw print, claws and all." },
            { "Campsite_Campfire|Dinner0/[CHARACTERS]/Mord - music", "Mord sits cross-legged in a bright green chair, with a hot dog in each hand." },
            { "Campsite_Campfire|Dinner0/[CHARACTERS]/Ben - music", "Ben sits hunched forward in a green chair, and studies the hot dog in his hands." },
            { "Campsite_Campfire|Dinner0/[CHARACTERS]/Brad - music", "Brad sits in an orange chair, a hot dog raised in one hand, a can of beer in the other." },
            { "Campsite_Campfire|Dinner1/[CHARACTERS]/Cloanne_Dinner1", "Cloanne sits up straight in an orange sweater, arms hanging down. A can of beer stands on the ground beside her." },
            { "Campsite_Campfire|Dinner2/[CHARACTERS]/Brad - music", "Brad has turned his head away, to look at the others. One hand rests on his beer." },
            { "Campsite_Campfire|Dinner3/[CHARACTERS]/Mord - music", "Mord leans far back, frowning. One hot dog lies in her lap, and she holds the other behind her head." },
            { "Campsite_Campfire|Dinner4/[CHARACTERS]/Ben - music", "Ben leans as far sideways as the chair allows, away from a thick cloud of smoke." },
            { "Campsite_Campfire|Dinner4/[CHARACTERS]/Brad - music", "Brad sits back and holds up his can of beer." },
            { "Campsite_Campfire|Dinner5/[CHARACTERS]/Cloanne_Dinner5", "Cloanne looks down at her hands, a cigarette in one and a yellow lighter in the other." },
            { "Campsite_Campfire|Dinner6/[CHARACTERS]/Mord - Dinner6", "The fire has burned lower. Mord lies back in the chair, head tipped back, hands on her stomach." },
            { "Campsite_Campfire|Dinner6/[CHARACTERS]/Ben - Dinner6", "Ben has a big red flashlight between his knees, switched off, and looks away to the side." },
            { "Campsite_Campfire|Dinner7/[CHARACTERS]/Brad - Dinner7", "Cloanne has got up. She stands next to Brad, one hand on her hip, and holds out a big bottle." },
            { "Campsite_Campfire|Dinner8/[CHARACTERS]/Cloanne_Dinner", "Cloanne sits cross-legged, with both hands around a dark mug with a grinning pumpkin on it." },
            { "Campsite_Campfire|Dinner9/[CHARACTERS]/Mord - music", "Mord hangs back in the chair, eyes half closed, with a sour frown. The hot dogs are gone." },
            { "Campsite_Campfire|rats0/[CHARACTERS]/Ben - music", "Ben sits up straight, with the big red flashlight in both arms, and stares ahead through his round glasses." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera - dinner_goodnight (1)/TargetBen", "Ben sits on the edge of his chair, facing you, arms hanging down. The big flashlight still hangs on his chest, and his round glasses shine pale in the dark." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera - dinner_goodnight (1)/TargetBrad", "It's late now, and very dark. Brad sits with his arms crossed." },
            { "Campsite_Campfire|Dinner11/[CHARACTERS]/Cloanne - music", "Cloanne has the big bottle across her lap, and stares straight ahead." },
            { "Campsite_Campfire|Dinner11/[CHARACTERS]/Mord - music", "Mord sits with one arm slung over the back of the chair, eyes shut, smiling a little." },
            { "Campsite_Campfire|diablo0/[CHARACTERS]/Brad - music", "Brad has got up, and stands in front of his chair." },
            { "Campsite_Campfire|diablo1/[CHARACTERS]/Mord - diablo1", "Mord sits up straight in her chair, elbows out and hands on the armrests, with a serious face." },
            { "Campsite_Campfire|diablo1/[CHARACTERS]/Ben - diablo1", "Ben stands up, with one hand in the air. The big flashlight hangs on his chest." },
            { "Campsite_Campfire|dinner_goodnight/[CHARACTERS]/Cloanne - dinner_goodnight", "Cloanne yawns behind her hand. Brad stands next to her chair and looks down at her." },
            { "Beach_KidsAtTheBeach|foundspot4/Mord/CameraTarget - MORD", "Mord sits close beside you, face turned to the sea." },
            { "Beach_KidsAtTheBeach|foundspot4/CameraTarget - OCEAN", "The dark sand runs down to the sea, a thin blue line far off. Above it is a huge night sky full of stars, with a big, pale green full moon and a few long strips of cloud." },
            { "Beach_KidsAtTheBeach|foundspot4/HeadBack/CameraTarget - HEADBACK", "Behind you, the pale trunks at the edge of the woods. That's the way back." },
            { "Campsite_LateNight|thetalk 2/cloanne_smoking_loop/Cloanne Look At Target", "Cloanne sits back with a cigarette in her hand, and a puff of smoke hangs beside her head. In the dark behind her, Glowbones the skeleton glows green." },
            { "Campsite_AuntInTent|PointsOfInterestRig/LookTarget_Start", "Two big mesh windows, with tree trunks and leaves behind them." },
            { "Campsite_AuntInTent|PointsOfInterestRig/LookTarget_Forward", "The closed tent door, past Cloanne's own feet and a heap of sleeping bags." },
            { "Campsite_AuntInTent|Book", "Cloanne lies on her back, head propped up, with a pink paperback close to her face." },
            { "Entrance_CheckIn|incar0/MORD/Mord - CameraTarget", "Mord slouches in the back seat with her legs up, one arm stretched out over a big green bag." },
            { "Entrance_CheckIn|incar0/BEN/Ben - CameraTarget", "Ben sits up straight in the back seat, in an orange T-shirt with a purple stripe, his round glasses all white with light." },
            { "Entrance_CheckIn|incar0/BRAD/Brad - CameraTarget", "Brad stands beside the car in a cream T-shirt, one hand behind his head." },
            { "Entrance_CheckIn|incar1/MORD", "Mord has turned sideways in the back seat, knees up, one arm hooked over the side of the car." },
            { "Entrance_CheckIn|incar1/BEN", "Ben leans his head all the way back and looks at the sky. He has a big, round blue bag in front of him." },
            { "Entrance_CheckIn|incar1/BRAD&CLOANNE", "Brad and Cloanne stand beside the car. Cloanne has her arms crossed and sunglasses hanging from her collar, and Brad has one hand behind his head." },
            { "Campsite_Campfire|Dinner10/[CHARACTERS]/Ben - music", "Ben sits quite still, arms straight down. The big flashlight hangs on his chest." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera - dinner_goodnight/TargetBen", "Ben sits cross-legged in his chair, with the big flashlight in his lap." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera - dinner_goodnight/TargetMord", "Mord sits with her legs crossed and one arm hung over the back of the chair, looking away to the side." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera - dinner_goodnight/TargetBrad", "Brad's chair is empty." },
            { "Campsite_LateNight|thetalk 2/Mord", "Mord sits forward in the green chair, hands on her knees, with a serious face. Firelight falls on her from below." },
            { "Campsite_Campfire|PointsOfInterestPlayerAndCamera/TargetCloanne", "Cloanne sits back in an orange sweater and looks straight ahead, with a hot dog in one hand and a can of beer beside the other." },
        };

        // ---- Things that happen without words ----

        public static string Happening(string scene, string label) { return Get(Happenings, scene + "|" + label) ?? Get(Happenings, label); }

        private static readonly Dictionary<string, string> Happenings = new Dictionary<string, string>
        {
            { "Campsite_Unpack|Drop the bundle", "Brad drops the firewood beside the fire pit." },
            { "Campsite_Unpack|Grab tent", "Brad pulls the rolled-up tent out of the trunk, and carries it by one hand." },
            { "Campsite_Unpack|Set up tent", "The tent goes up, big and sea-green, with two doors side by side. When Brad looks around, the fire is burning, and folding chairs stand around it." },
            { "Campsite_Unpack|Grab beer", "Brad takes a can of beer from the cooler." },
            { "Campsite_Unpack|Grab stuff", "Brad lifts a box full of food and kitchen things out of the trunk." },
            { "Campsite_Unpack|Set stuff on table", "Brad unpacks the box on the picnic table." },
            { "Campsite_Unpack|Grab glowbones", "Brad picks up Glowbones, a small plastic skeleton in glow-in-the-dark green." },
            { "Campsite_Unpack|Pop a squat", "Brad sinks into a bright green lounge chair next to the fire. Cloanne sits across from him with a beer." },
            { "RV_UncleGetWood|Grab a bundle", "Brad hoists a bundle of firewood under one arm, and heads back to the campsite." },
            { "Beach_KidsAtTheBeach|Cute spot", "The two of them settle down on the sand. Ben puts down the flashlight, and Mord takes off the big jacket." },
            { "Campsite_LateNight|Grab smokes", "Cloanne takes her cigarettes from the table." },
            { "Campsite_Morning|Grab breakfast", "Mord helps herself to breakfast." },
            { "Campsite_Pack|Stuff to pack", "Brad takes the box under one arm." },
            { "Campsite_Pack|Pack stuff", "The box goes into the trunk, next to the paper towels and a rolled-up mat." },
            { "Campsite_Pack|Grab glowbones", "Brad hoists Glowbones over his shoulder. The green skull grins backwards." },
            { "Campsite_Pack|Pack glowbones", "Glowbones goes into the trunk." },
            { "Campsite_TheStick|Put the stick in the pit", "The perfect stick is laid in the fire pit." },
        };

        // Silent scenes, by the part of the story that starts them: seconds, then what's seen.
        public static string Silent(string scene, string beat) { return Get(Silents, scene + "|" + beat); }

        private static readonly Dictionary<string, string> Silents = new Dictionary<string, string>
        {
            { "Campsite_Morning|playing-as-aunt", "0 You are Cloanne now. It's a little lighter. The fire burns, and Ben sits next to it, by the cooler, with a pot of coffee." },
            { "Campsite_Morning|playing-as-mord", "0 You are Mord now. The sky has turned pale green. Cloanne stands at the picnic table with her arms crossed, and Ben sits by the fire." },
            { "Campsite_Morning|playing-as-uncle", "0 You are Brad now. Warm, golden light. The fire burns high, and the other three sit around it." },
            { "Canyon_TheFight|fight-state 3", "0 The trail has reached the edge of a high cliff. Beyond it there's only pale yellow haze." },
            { "Canyon_TheFight|PlayerDisconnectTrigger", "0.5 You are Brad now. Cloanne has walked on alone, and stands at the very edge, arms crossed." },
            { "Canyon_TheFight|fight-state 4", "0 They walk on in single file, up a narrow ridge: Brad in front, Cloanne behind." },
            { "Canyon_TheFight|fight-state 6", "0 You are Brad now. A wooden fence runs along the edge of the cliff. Cloanne stands at the fence with a blue bottle, her back to the path." },
            { "Canyon_TheFight|fight-state 7", "0 You are Cloanne now, with your red top tied round your waist. Brad stands alone at the far end of the fence, looking out into the haze." },
            { "Canyon_TheFight|fight-state 8", "0 You are both of them again, side by side. The path goes on along the fence, between tall trees." },
            { "Campsite_Kiss|kiss-state 2", "0.5 The two of them from behind, on the bench of the picnic table. Mord leans her head against Ben." },
            { "Creek_FindTheStick|Camera Animator", "1 You look straight up at bright yellow-green leaves against a pale sky, slowly turning." },
            { "Campsite_Pack|kids_arrive", "0 Ben and Mord are back. Mord has climbed onto the picnic table, and holds a big forked stick up in the air." },
            { "Campsite_TheStick|firepit", "0 The other three have gone over to the red car. You still have the stick, and the fire pit lies ahead." },
            { "Campsite_TheStick|Credits", "0 The red car pulls away to the right, in a cloud of dust. / 3 The campsite is empty. Slowly it gets dark." },
            { "Campsite_TheStick|ben-stick-1", "0 You are Ben now, and you have the stick." },
            { "Campsite_TheStick|ben-stick-2", "0 You are Ben now, and you have the stick." },
            { "Campsite_TheStick|brad-stick-1", "0 You are Brad now, and you have the stick." },
            { "Campsite_TheStick|brad-stick-2", "0 You are Brad now, and you have the stick." },
            { "Campsite_TheStick|cloanne-stick-1", "0 You are Cloanne now, and you have the stick." },
            { "Campsite_TheStick|cloanne-stick-2", "0 You are Cloanne now, and you have the stick." },
            { "Entrance_CheckIn|intro", "2 High up among the redwoods, green branches sway against a pale yellow sky, and the view sinks slowly down along the tall, straight trunks. / 16 Down on the ground, two people stand at a notice board with a little roof. Beside them waits an open red car, with two more in the back seat." },
            { "Entrance_CheckIn|outcar0", "0 You are Brad now, out of the car. Cloanne stands by the notice board, in a cream sleeveless top with a red collar and teal pants." },
            { "Campsite_Campfire|Dinner0", "1 Night has fallen, with a deep red glow low in the sky. Between tall, dark trees, a campfire lights up a small circle on the ground." },
            { "Entrance_Ending_Demo|Camera", "0.5 From behind the trees, the view glides sideways past the little brown booth at the entrance. / 3 An open red car rolls in along the road. A woman in sunglasses is at the wheel, and a man next to her rests his arm on the door. Then a big tree trunk covers everything." },
            { "Campsite_Campfire|diablo2", "0 Brad holds out the big, empty glass bottle. A burning match drops in through the neck and falls to the bottom. / 2 A ring of flame, blue below and yellow above, lights up inside the glass." },
        };

        // Each person's picture with the name their description starts with ("Mord, ..."); the
        // unnamed teenagers and the dad have none.
        public static IEnumerable<KeyValuePair<string, string>> PeopleNames()
        {
            foreach (KeyValuePair<string, string> p in People)
            {
                string name = p.Value.Split(',', ':', ' ')[0];
                if (name.Length > 1 && char.IsUpper(name[0]) && name != "A" && name != "The") yield return new KeyValuePair<string, string>(p.Key, name);
            }
        }

        public static string Ambient(string what) { return Get(Ambients, what); }

        private static readonly Dictionary<string, string> Ambients = new Dictionary<string, string>
        {
            { "layer 1", "Brad takes a sip of beer." },
            { "tumble", "Mord tips up onto her hands, legs in the air, and lands on her bottom in a spray of sand." },
            { "cartwheel", "Mord throws her arms up, wheels over on one hand, and lands on her feet." },
        };
    }
}
