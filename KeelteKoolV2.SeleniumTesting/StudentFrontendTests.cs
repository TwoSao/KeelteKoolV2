using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace KeelteKoolV2.SeleniumTesting
{
    /// <summary>
    /// Õpilaste (Students) kasutajaliidese Selenium testid: CRUD (order 1-4) ning neli lisatesti (order 5-8).
    /// Rakendus peab testide käivitamise ajal töötama aadressil <see cref="BaseUrl"/>.
    /// CRUD testid jagavad ühte unikaalset õpilast (<see cref="thisRunLastName"/>), seega käivituvad need kindlas järjekorras.
    /// Lisatestid loovad ja kustutavad oma andmed ise ning ei sõltu CRUD testidest.
    /// </summary>
    [TestCaseOrderer("KeelteKoolV2.SeleniumTesting.PriorityOrderer", "KeelteKoolV2.SeleniumTesting")]
    public class StudentFrontendTests
    {
        private const string BaseUrl = "https://localhost:7191/";

        // algandmed (create) ja uued andmed (update)
        private const string FirstNameCreate = "Mari";
        private const string FirstNameUpdate = "Liisa";

        /// <summary>Selle testijooksu unikaalne perenimi (Guid), mille järgi õpilast tabelist otsitakse.</summary>
        public static string thisRunLastName { get; set; } = "";

        /// <summary>
        /// Test, mis loob uue õpilase unikaalse perenimega ning kontrollib, et õpilane ilmub nimekirja
        /// õigete andmetega (eesnimi, perenimi).
        /// </summary>
        [Fact]
        [Order(1)]
        public void Should_NavigateToIndex_AddStudentWithUniqueData_ReturnToIndex()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
                string uniqueLastName = DataEntry_Student(driver, FirstNameCreate);
                thisRunLastName = uniqueLastName;
                driver.FindElement(By.Id("CU_Create_BTN")).Click();

                /* kontroll */
                IWebElement? row = FindRowByLastName(driver, uniqueLastName);
                Assert.NotNull(row);
                Assert.Equal(FirstNameCreate, row!.FindElement(By.Id("IndexTableStudentFirstName")).Text);
                Assert.Equal(uniqueLastName, row.FindElement(By.Id("IndexTableStudentLastName")).Text);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis avab eelnevalt loodud õpilase andmete vaate ning kontrollib, et kõik väljad
        /// (id, eesnimi, perenimi) on täidetud ja vastavad loomisel sisestatule.
        /// </summary>
        [Fact]
        [Order(2)]
        public void Should_NavigateToDetailsOfAStudent_WithPreviouslyCreatedUniqueData()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                ClickRowAction(driver, thisRunLastName, "IndexTableStudentDetails_BTN");

                string detailsId = driver.FindElement(By.Id("DD_StudentGuid")).Text;
                string detailsFirstName = driver.FindElement(By.Id("DD_StudentFirstName")).Text;
                string detailsLastName = driver.FindElement(By.Id("DD_StudentLastName")).Text;

                /* kontroll */
                Assert.True(Guid.TryParse(detailsId, out Guid parsedId));
                Assert.NotEqual(Guid.Empty, parsedId);
                Assert.Equal(FirstNameCreate, detailsFirstName);
                Assert.Equal(thisRunLastName, detailsLastName);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis muudab eelnevalt loodud õpilase eesnime (perenimi jääb samaks), salvestab muudatuse
        /// ning kontrollib andmete vaates, et eesnimi on uus ja perenimi (unikaalne tunnus) on muutumatu.
        /// </summary>
        [Fact]
        [Order(3)]
        public void Should_UpdateDetailsOfUniqueStudent_WithNewData()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                /* tegevus */
                ClickRowAction(driver, thisRunLastName, "IndexTableStudentUpdate_BTN");

                SetField(driver, "CU_Student_FirstName", FirstNameUpdate);
                driver.FindElement(By.Id("CU_Update_BTN")).Click(); // salvestamine viib andmete vaatesse

                string detailsFirstName = driver.FindElement(By.Id("DD_StudentFirstName")).Text;
                string detailsLastName = driver.FindElement(By.Id("DD_StudentLastName")).Text;

                /* kontroll */
                Assert.Equal(FirstNameUpdate, detailsFirstName);
                Assert.NotEqual(FirstNameCreate, detailsFirstName);
                Assert.Equal(thisRunLastName, detailsLastName);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis kustutab eelnevalt loodud ja muudetud õpilase kustutamisvaatest ning kontrollib,
        /// et õpilast enam nimekirjas ei ole.
        /// </summary>
        [Fact]
        [Order(4)]
        public void Should_DeleteUniqueStudent_FromDeleteView()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                Assert.NotNull(FindRowByLastName(driver, thisRunLastName)); // kontrollime, et kustutatav olemas on

                /* tegevus */
                ClickRowAction(driver, thisRunLastName, "IndexTableStudentDelete_BTN");
                driver.FindElement(By.Id("DeleteDelete_BTN")).Click();

                /* kontroll */
                Assert.Null(FindRowByLastName(driver, thisRunLastName));
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis vajutab menüüs lingile "Õpilased" ning kontrollib, et avaneb õpilaste nimekiri:
        /// aadress sisaldab "/Students", pealkiri on "Õpilased" ning tabel ja "Lisa õpilane" nupp on nähtaval.
        /// </summary>
        [Fact]
        [Order(5)]
        public void Should_OpenStudentsIndex_FromNavigationMenu()
        {
            /* ülesseade */
            IWebDriver driver = CreateDriver();
            try
            {
                driver.Url = BaseUrl;

                /* tegevus */
                driver.FindElement(By.Id("Nav_Students_LNK")).Click();

                /* kontroll */
                Assert.Contains("/Students", driver.Url);
                Assert.Equal("Õpilased", driver.FindElement(By.TagName("h1")).Text);
                Assert.True(driver.FindElement(By.Id("IndexTable")).Displayed);
                Assert.True(driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Displayed);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis proovib luua õpilast tühjade kohustuslike väljadega (eesnimi, perenimi).
        /// Kontrollib, et vormil kuvatakse veateated, kasutaja jääb lisamisvaatesse
        /// ja nimekirja ei lisandu ühtegi uut rida.
        /// </summary>
        [Fact]
        [Order(6)]
        public void Should_NotCreateStudent_WhenRequiredFieldsAreEmpty()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            try
            {
                int rowsBefore = GetRows(driver).Count;
                driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();

                /* tegevus */
                driver.FindElement(By.Id("CU_Create_BTN")).Click();

                /* kontroll */
                Assert.Contains("/Students/Create", driver.Url);
                Assert.NotEmpty(driver.FindElement(By.CssSelector("[data-valmsg-for='FirstName']")).Text);
                Assert.NotEmpty(driver.FindElement(By.CssSelector("[data-valmsg-for='LastName']")).Text);

                driver.Url = BaseUrl + "Students";
                Assert.Equal(rowsBefore, GetRows(driver).Count);
            }
            finally
            {
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis loob ajutise õpilase, avab kustutamisvaate ja vajutab "Tühista".
        /// Kontrollib, et kasutaja jõuab tagasi nimekirja ning õpilane on endiselt olemas.
        /// Lõpus kustutab ajutise õpilase.
        /// </summary>
        [Fact]
        [Order(7)]
        public void Should_KeepStudent_WhenDeleteIsCancelled()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string lastName = CreateStudentViaUi(driver, "Peeter");
            try
            {
                /* tegevus */
                ClickRowAction(driver, lastName, "IndexTableStudentDelete_BTN");
                Assert.Equal(lastName, driver.FindElement(By.Id("DD_StudentLastName")).Text); // oleme õige õpilase kustutusvaates
                driver.FindElement(By.Id("DeleteCancel_BTN")).Click();

                /* kontroll */
                Assert.EndsWith("/Students", driver.Url.TrimEnd('/'));
                Assert.NotNull(FindRowByLastName(driver, lastName));
            }
            finally
            {
                CleanupStudent(driver, lastName);
                driver.Quit();
            }
        }

        /// <summary>
        /// Test, mis loob ajutise õpilase, avab muutmisvaate ning kontrollib, et vorm on täidetud olemasolevate andmetega.
        /// Seejärel muudab eesnime, aga vajutab salvestamise asemel "Tagasi" - kontrollib, et muudatust ei salvestatud.
        /// Lõpus kustutab ajutise õpilase.
        /// </summary>
        [Fact]
        [Order(8)]
        public void Should_PrefillUpdateForm_AndNotSaveChanges_WhenUserGoesBack()
        {
            /* ülesseade */
            IWebDriver driver = TestSetup_NavigateToIndex();
            string lastName = CreateStudentViaUi(driver, "Juhan");
            try
            {
                /* tegevus */
                ClickRowAction(driver, lastName, "IndexTableStudentUpdate_BTN");

                string prefilledFirstName = driver.FindElement(By.Id("CU_Student_FirstName")).GetAttribute("value") ?? "";
                string prefilledLastName = driver.FindElement(By.Id("CU_Student_LastName")).GetAttribute("value") ?? "";

                SetField(driver, "CU_Student_FirstName", "Salvestamata");
                driver.FindElement(By.Id("CU_Cancel_BTN")).Click();

                /* kontroll */
                Assert.Equal("Juhan", prefilledFirstName);
                Assert.Equal(lastName, prefilledLastName);

                IWebElement? row = FindRowByLastName(driver, lastName);
                Assert.NotNull(row);
                Assert.Equal("Juhan", row!.FindElement(By.Id("IndexTableStudentFirstName")).Text);
            }
            finally
            {
                CleanupStudent(driver, lastName);
                driver.Quit();
            }
        }

        /* ---------- abimeetodid ---------- */

        /// <summary>Loob Chrome draiveri, mis aktsepteerib arenduse enda allkirjastatud HTTPS sertifikaati.</summary>
        private static IWebDriver CreateDriver()
        {
            var options = new ChromeOptions { AcceptInsecureCertificates = true };
            IWebDriver driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            return driver;
        }

        /// <summary>Ülesseade: loob draiveri, avab avalehe ja vajutab menüüs lingile "Õpilased".</summary>
        private static IWebDriver TestSetup_NavigateToIndex()
        {
            IWebDriver driver = CreateDriver();
            driver.Url = BaseUrl;
            driver.FindElement(By.Id("Nav_Students_LNK")).Click();
            return driver;
        }

        /// <summary>Tagastab nimekirja tabeli andmeread (päisrida välja arvatud).</summary>
        private static List<IWebElement> GetRows(IWebDriver driver)
        {
            return driver.FindElement(By.Id("IndexTable")).FindElements(By.CssSelector("tbody tr")).ToList();
        }

        /// <summary>Otsib tabelist rea perenime järgi, tagastab null kui ei leia.</summary>
        private static IWebElement? FindRowByLastName(IWebDriver driver, string lastName)
        {
            return GetRows(driver).FirstOrDefault(r => r.FindElement(By.Id("IndexTableStudentLastName")).Text == lastName);
        }

        /// <summary>Vajutab etteantud perenimega rea tegevusnupule (andmed/muuda/kustuta).</summary>
        private static void ClickRowAction(IWebDriver driver, string lastName, string buttonId)
        {
            IWebElement? row = FindRowByLastName(driver, lastName);
            Assert.True(row != null, $"Õpilast perenimega '{lastName}' ei leitud nimekirjast.");
            row!.FindElement(By.Id(buttonId)).Click();
        }

        /// <summary>Asendab välja sisu uue väärtusega.</summary>
        private static void SetField(IWebDriver driver, string fieldId, string value)
        {
            IWebElement field = driver.FindElement(By.Id(fieldId));
            field.Clear();
            field.SendKeys(value);
        }

        /// <summary>Täidab lisamisvormi, perenimeks pannakse uus Guid. Tagastab perenime.</summary>
        private static string DataEntry_Student(IWebDriver driver, string firstName)
        {
            string uniqueLastName = Guid.NewGuid().ToString();
            SetField(driver, "CU_Student_FirstName", firstName);
            SetField(driver, "CU_Student_LastName", uniqueLastName);
            return uniqueLastName;
        }

        /// <summary>Loob õpilase kasutajaliidese kaudu (nimekirjast alustades) ja tagastab tema unikaalse perenime.</summary>
        private static string CreateStudentViaUi(IWebDriver driver, string firstName)
        {
            driver.FindElement(By.Id("IndexCreateNewStudent_BTN")).Click();
            string lastName = DataEntry_Student(driver, firstName);
            driver.FindElement(By.Id("CU_Create_BTN")).Click();
            return lastName;
        }

        /// <summary>Kustutab testi ajutise õpilase (kui on veel olemas), et testid andmebaasi ei risustaks.</summary>
        private static void CleanupStudent(IWebDriver driver, string lastName)
        {
            try
            {
                driver.Url = BaseUrl + "Students";
                IWebElement? row = FindRowByLastName(driver, lastName);
                if (row == null) return;
                row.FindElement(By.Id("IndexTableStudentDelete_BTN")).Click();
                driver.FindElement(By.Id("DeleteDelete_BTN")).Click();
            }
            catch (WebDriverException)
            {
                // koristamine ei tohi testi tulemust varjata
            }
        }
    }
}
