using FavoriteProperty.Models;

namespace FavoriteProperty.Data
{
    public static class PropertyStore
    {
        public static List<Property> Properties = new()
        {
            new Property
            {
                Id = "p1",
                Title = "Grand Bangkok Boulevard State Bangna : แกรนด์ บางกอก บูเลอวาร์ด สเตต บางนา, กรุงเทพ",
                Location = "Bangkok",
                Price = 50900000,
                ImageUrl = "https://th1-cdn.pgimgs.com/project-listing-project/60112956/PLPHO.130561826.V800/Grand-Bangkok-Boulevard-State-Bangna.jpg"
            },
            new Property
            {
                Id = "p2",
                Title = "Noble Aqua Riverfront Ratburana : โนเบิล เอควา ริเวอร์ฟร้อนท์ ราษฎร์บูรณะ, กรุงเทพ",
                Location = "Bangkok",
                Price = 220000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/project-listing-project/11487579/PLPHO.124529422.V800/Noble-Aqua-Riverfront-Ratburana.jpg"
            },
            new Property
            {
                Id = "p3",
                Title = "Reignwood Park : เรนวูด ปาร์ค, ปทุมธานี",
                Location = "Patumthani",
                Price = 16800000,
                ImageUrl = "https://th1-cdn.pgimgs.com/project-listing-project/60087154/PLPHO.130244260.V800/Reignwood-Park-%E0%B9%80%E0%B8%A3%E0%B8%99%E0%B8%A7%E0%B8%B9%E0%B8%94-%E0%B8%9B%E0%B8%B2%E0%B8%A3%E0%B9%8C%E0%B8%84-%E0%B8%A5%E0%B8%B3%E0%B8%A5%E0%B8%B9%E0%B8%81%E0%B8%81%E0%B8%B2-Thailand.jpg"
            },
            new Property
            {
                Id = "p4",
                Title = "Narinsiri Rama 9-Krungthep Kreetha : ณริณสิริ พระราม 9 - กรุงเทพกรีฑา, กรุงเทพ",
                Location = "Bangkok",
                Price = 29900000,
                ImageUrl = "https://th1-cdn.pgimgs.com/project-listing-project/11590726/PLPHO.130317594.V800/Narinsiri-Rama-9-Krungthep-Kreetha-%E0%B8%93%E0%B8%A3%E0%B8%B4%E0%B8%93%E0%B8%AA%E0%B8%B4%E0%B8%A3%E0%B8%B4-%E0%B8%9E%E0%B8%A3%E0%B8%B0%E0%B8%A3%E0%B8%B2%E0%B8%A1-9-%E0%B8%81%E0%B8%A3%E0%B8%B8%E0%B8%87%E0%B9%80%E0%B8%97%E0%B8%9E%E0%B8%81%E0%B8%A3%E0%B8%B5%E0%B8%91%E0%B8%B2-%E0%B8%AA%E0%B8%B0%E0%B8%9E%E0%B8%B2%E0%B8%99%E0%B8%AA%E0%B8%B9%E0%B8%87-Thailand.jpg"
            },
            new Property
            {
                Id = "p5",
                Title = "Narasiri Krungthep Kreetha : นาราสิริ กรุงเทพกรีฑา, กรุงเทพ",
                Location = "Bangkok",
                Price = 15000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/10628086/UPHO.113280698.V800/Narasiri-Krungthep-Kreetha-%E0%B8%99%E0%B8%B2%E0%B8%A3%E0%B8%B2%E0%B8%AA%E0%B8%B4%E0%B8%A3%E0%B8%B4-%E0%B8%81%E0%B8%A3%E0%B8%B8%E0%B8%87%E0%B9%80%E0%B8%97%E0%B8%9E%E0%B8%81%E0%B8%A3%E0%B8%B5%E0%B8%91%E0%B8%B2-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%81%E0%B8%B0%E0%B8%9B%E0%B8%B4-Thailand.jpg"
            },
            new Property
            {
                Id = "p6",
                Title = "The Gentry Phatthanakan 2 : เดอะ เจนทริ พัฒนาการ 2, กรุงเทพ",
                Location = "Bangkok",
                Price = 55000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500039272/UPHO.132696328.V800/The-Gentry-Phatthanakan-2-%E0%B9%80%E0%B8%94%E0%B8%AD%E0%B8%B0-%E0%B9%80%E0%B8%88%E0%B8%99%E0%B8%97%E0%B8%A3%E0%B8%B4-%E0%B8%9E%E0%B8%B1%E0%B8%92%E0%B8%99%E0%B8%B2%E0%B8%81%E0%B8%B2%E0%B8%A3-2-%E0%B8%AA%E0%B8%A7%E0%B8%99%E0%B8%AB%E0%B8%A5%E0%B8%A7%E0%B8%87-Thailand.jpg"
            },
            new Property
            {
                Id = "p7",
                Title = "Nantawan Rama 9 - New Krungthepkreetha : นันทวัน พระราม 9 ",
                Location = "Bangkok",
                Price = 55000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500073381/UPHO.133137106.V800/Nantawan-Rama-9-New-Krungthepkreetha-%E0%B8%99%E0%B8%B1%E0%B8%99%E0%B8%97%E0%B8%A7%E0%B8%B1%E0%B8%99-%E0%B8%9E%E0%B8%A3%E0%B8%B0%E0%B8%A3%E0%B8%B2%E0%B8%A1-9-%E0%B8%81%E0%B8%A3%E0%B8%B8%E0%B8%87%E0%B9%80%E0%B8%97%E0%B8%9E%E0%B8%81%E0%B8%A3%E0%B8%B5%E0%B8%91%E0%B8%B2%E0%B8%95%E0%B8%B1%E0%B8%94%E0%B9%83%E0%B8%AB%E0%B8%A1%E0%B9%88-%E0%B8%AA%E0%B8%B0%E0%B8%9E%E0%B8%B2%E0%B8%99%E0%B8%AA%E0%B8%B9%E0%B8%87-Thailand.jpg"
            },
            new Property
            {
                Id = "p8",
                Title = "Anasiri Salaya-Pinklao : อณาสิริ ศาลายา-ปิ่นเกล้า, นนทบุรี",
                Location = "Nonthaburi",
                Price = 6700000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/60243638/UPHO.132369912.V800/Anasiri-Salaya-Pinklao-%E0%B8%AD%E0%B8%93%E0%B8%B2%E0%B8%AA%E0%B8%B4%E0%B8%A3%E0%B8%B4-%E0%B8%A8%E0%B8%B2%E0%B8%A5%E0%B8%B2%E0%B8%A2%E0%B8%B2-%E0%B8%9B%E0%B8%B4%E0%B9%88%E0%B8%99%E0%B9%80%E0%B8%81%E0%B8%A5%E0%B9%89%E0%B8%B2-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%81%E0%B8%A3%E0%B8%A7%E0%B8%A2-Thailand.jpg"
            },
            new Property
            {
                Id = "p9",
                Title = "Setthasiri Chaengwattana-Prachachuen 2 : เศรษฐสิริ แจ้งวัฒนะ",
                Location = "Bangkok",
                Price = 26000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500043753/UPHO.132757421.V800/Setthasiri-Chaengwattana-Prachachuen-2-%E0%B9%80%E0%B8%A8%E0%B8%A3%E0%B8%A9%E0%B8%90%E0%B8%AA%E0%B8%B4%E0%B8%A3%E0%B8%B4-%E0%B9%81%E0%B8%88%E0%B9%89%E0%B8%87%E0%B8%A7%E0%B8%B1%E0%B8%92%E0%B8%99%E0%B8%B0-%E0%B8%9B%E0%B8%A3%E0%B8%B0%E0%B8%8A%E0%B8%B2%E0%B8%8A%E0%B8%B7%E0%B9%88%E0%B8%99-2-%E0%B8%9B%E0%B8%B2%E0%B8%81%E0%B9%80%E0%B8%81%E0%B8%A3%E0%B9%87%E0%B8%94-Thailand.jpg"
            },
            new Property
            {
                Id = "p10",
                Title = "Mantana Bangna Km.15 : บ้านมัณฑนา บางนา กม. 15, สมุทรปราการ",
                Location = "Samutprakarn",
                Price = 43000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500043712/UPHO.132756810.V800/Mantana-Bangna-Km-15-%E0%B8%9A%E0%B9%89%E0%B8%B2%E0%B8%99%E0%B8%A1%E0%B8%B1%E0%B8%93%E0%B8%91%E0%B8%99%E0%B8%B2-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%99%E0%B8%B2-%E0%B8%81%E0%B8%A1-15-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%9E%E0%B8%A5%E0%B8%B5-Thailand.jpg"
            },
            new Property
            {
                Id = "p11",
                Title = "Vi Ari : วี อารีย์, กรุงเทพ",
                Location = "Bangkok",
                Price = 1044000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500043673/UPHO.132756173.V800/Vi-Ari-%E0%B8%A7%E0%B8%B5-%E0%B8%AD%E0%B8%B2%E0%B8%A3%E0%B8%B5%E0%B8%A2%E0%B9%8C-%E0%B8%9E%E0%B8%8D%E0%B8%B2%E0%B9%84%E0%B8%97-Thailand.jpg"
            },
            new Property
            {
                Id = "p12",
                Title = "เดอะ ซิตี้ บางนา 3, สมุทรปราการ",
                Location = "Samutprakarn",
                Price = 26000000,
                ImageUrl = "https://th1-cdn.pgimgs.com/listing/500043607/UPHO.132755418.V800/%E0%B9%80%E0%B8%94%E0%B8%AD%E0%B8%B0-%E0%B8%8B%E0%B8%B4%E0%B8%95%E0%B8%B5%E0%B9%89-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%99%E0%B8%B2-3-%E0%B8%9A%E0%B8%B2%E0%B8%87%E0%B8%9E%E0%B8%A5%E0%B8%B5-Thailand.jpg"
            }

        };
    }
}
