using ApiService;
using Model;
using System.Xml;
namespace TestApi
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            #region Difficulty Tests

            //select all
            Service servdif = new Service();
            DifficultyList difList = await servdif.SelectAllDifficulties();
            foreach (var dif in difList)
            {
                await Console.Out.WriteLineAsync($"{dif.Id} - {dif.Status}");
            }
            Console.WriteLine(difList.Count);

            //insert
            Difficulty testDiff = new Difficulty { Status = "Test" };
            await servdif.InsertADifficulty(testDiff);
            difList = await servdif.SelectAllDifficulties();
            foreach (var dif in difList)
            {
                await Console.Out.WriteLineAsync($"{dif.Id} - {dif.Status}");
            }
            Console.WriteLine(difList.Count);

            //update
            Difficulty upddif = difList.Last();
            upddif.Status = "UpdatedTest";
            await servdif.UpdateADifficulty(upddif);
            difList = await servdif.SelectAllDifficulties();
            foreach (var dif in difList)
            {
                await Console.Out.WriteLineAsync($"{dif.Id} - {dif.Status}");
            }
            Console.WriteLine(difList.Count);

            //delete
            int difId = difList.Last().Id;
            await servdif.DeleteADifficulty(difId);

            difList = await servdif.SelectAllDifficulties();
            Console.WriteLine(difList.Count);

            #endregion

            #region Language Tests

            //select all
            Service servlng = new Service();
            LanguageList lngList = await servlng.SelectAllLanguages();
            foreach (var lan in lngList)
            {
                await Console.Out.WriteLineAsync($"{lan.Id} - {lan.Name}");
            }
            Console.WriteLine(lngList.Count);

            //insert
            Language testLang = new Language { Name = "Test" };
            await servlng.InsertALanguage(testLang);
            lngList = await servlng.SelectAllLanguages();
            foreach (var lan in lngList)
            {
                await Console.Out.WriteLineAsync($"{lan.Id} - {lan.Name}");
            }
            Console.WriteLine(lngList.Count);

            //update
            Language updlng = lngList.Last();
            updlng.Name = "UpdatedTest";
            await servlng.UpdateALanguage(updlng);
            lngList = await servlng.SelectAllLanguages();
            foreach (var lan in lngList)
            {
                await Console.Out.WriteLineAsync($"{lan.Id} - {lan.Name}");
            }
            Console.WriteLine(lngList.Count);

            //delete
            int lanId = lngList.Last().Id;
            await servlng.DeleteALanguage(lanId);

            lngList = await servlng.SelectAllLanguages();
            Console.WriteLine(lngList.Count);

            #endregion

            #region Roles Tests

            // select all
            Service rolServ = new Service();
            RolesList rolList = await rolServ.SelectAllRoles();
            foreach (var rol in rolList)
            {
                await Console.Out.WriteLineAsync($"{rol.Desc}");
            }
            Console.WriteLine(rolList.Count);

            // insert
            Roles testRol = new Roles() { Desc = "Test" };
            await rolServ.InsertARoles(testRol);

            rolList = await rolServ.SelectAllRoles();
            foreach (var rol in rolList)
            {
                await Console.Out.WriteLineAsync($"{rol.Desc}");
            }
            Console.WriteLine(rolList.Count);

            // update
            Roles updRol = rolList.Last();
            updRol.Desc = "UpdatedTest";
            await rolServ.UpdateARoles(updRol);

            rolList = await rolServ.SelectAllRoles();
            foreach (var rol in rolList)
            {
                await Console.Out.WriteLineAsync($"{rol.Desc}");
            }
            Console.WriteLine(rolList.Count);

            // delete
            int rolId = rolList.Last().Id;
            await rolServ.DeleteARoles(rolId);

            rolList = await rolServ.SelectAllRoles();
            Console.WriteLine(rolList.Count);

            #endregion

            #region Person Tests

            // select all
            Service perServ = new Service();
            PersonList perList = await perServ.SelectAllPersons();
            foreach (var per in perList)
            {
                await Console.Out.WriteLineAsync($"{per.Username}");
            }
            Console.WriteLine(perList.Count);

            // insert
            Person testPer = new Person() { LanguageId = lngList[0], PassCode = "123", Username = "Test" };
            await perServ.InsertAPerson(testPer);

            perList = await perServ.SelectAllPersons();
            foreach (var per in perList)
            {
                await Console.Out.WriteLineAsync($"{per.Username}");
            }
            Console.WriteLine(perList.Count);

            // update
            Person updPer = perList.Last();
            updPer.Username = "UpdatedTest";
            await perServ.UpdateAPerson(updPer);

            perList = await perServ.SelectAllPersons();
            foreach (var per in perList)
            {
                await Console.Out.WriteLineAsync($"{per.Username}");
            }
            Console.WriteLine(perList.Count);

            // delete
            int perId = perList.Last().Id;
            await perServ.DeleteAPerson(perId);

            perList = await perServ.SelectAllPersons();
            Console.WriteLine(perList.Count);

            #endregion

            #region Admin Tests
            Service admServ = new Service();
            AdminList admList = await admServ.SelectAllAdmins();
            foreach (var adm in admList)
            {
                await Console.Out.WriteLineAsync($"{adm.Username}");
            }
            Console.WriteLine(admList.Count);

            // insert
            Admin testAdm = new Admin() { AccessLevel = 1, Username = "Test", PassCode = "admin123", LanguageId = lngList[0], RoleId = rolList[0] };
            await admServ.InsertAAdmin(testAdm);

            admList = await admServ.SelectAllAdmins();
            foreach (var adm in admList)
            {
                await Console.Out.WriteLineAsync($"{adm.Username}");
            }
            Console.WriteLine(admList.Count);

            // update
            Admin updAdm = admList.Last();
            updAdm.Username = "UpdatedTest";
            await admServ.UpdateAAdmin(updAdm);

            admList = await admServ.SelectAllAdmins();
            foreach (var adm in admList)
            {
                await Console.Out.WriteLineAsync($"{adm.Username}");
            }
            Console.WriteLine(admList.Count);

            // delete
            int admId = admList.Last().Id;
            await admServ.DeleteAAdmin(admId);

            admList = await admServ.SelectAllAdmins();
            Console.WriteLine(admList.Count);

            #endregion

            #region User Tests

            // select all
            Service usrServ = new Service();
            UserList usrList = await usrServ.SelectAllUsers();
            foreach (var usr in usrList)
            {
                await Console.Out.WriteLineAsync($"{usr.Username}");
            }
            Console.WriteLine(usrList.Count);

            // insert
            User testUsr = new User() { Username = "Test", PassCode = "user123", LanguageId = lngList[0], JoinDate = new DateTime(2008, 01, 10) };
            await usrServ.InsertAUser(testUsr);

            usrList = await usrServ.SelectAllUsers();
            foreach (var usr in usrList)
            {
                await Console.Out.WriteLineAsync($"{usr.Username}");
            }
            Console.WriteLine(usrList.Count);

            // update
            User updUsr = usrList.Last();
            updUsr.Username = "UpdatedTest";
            await usrServ.UpdateAUser(updUsr);

            usrList = await usrServ.SelectAllUsers();
            foreach (var usr in usrList)
            {
                await Console.Out.WriteLineAsync($"{usr.Username}");
            }
            Console.WriteLine(usrList.Count);

            // delete
            int usrId = usrList.Last().Id;
            await usrServ.DeleteAUser(usrId);

            usrList = await usrServ.SelectAllUsers();
            Console.WriteLine(usrList.Count);

            #endregion

            #region Game Tests

            // select all
            Service gamServ = new Service();
            GameList gamList = await gamServ.SelectAllGames();
            foreach (var gam in gamList)
            {
                await Console.Out.WriteLineAsync($"{gam.Desc}");
            }
            Console.WriteLine(gamList.Count);

            // insert
            Game testGam = new Game() { Desc = "Test" };
            await gamServ.InsertAGame(testGam);

            gamList = await gamServ.SelectAllGames();
            foreach (var gam in gamList)
            {
                await Console.Out.WriteLineAsync($"{gam.Desc}");
            }
            Console.WriteLine(gamList.Count);

            // update
            Game updGam = gamList.Last();
            updGam.Desc = "UpdatedTest";
            await gamServ.UpdateAGame(updGam);

            gamList = await gamServ.SelectAllGames();
            foreach (var gam in gamList)
            {
                await Console.Out.WriteLineAsync($"{gam.Desc}");
            }
            Console.WriteLine(gamList.Count);

            // delete
            int gamId = gamList.Last().Id;
            await gamServ.DeleteAGame(gamId);

            gamList = await gamServ.SelectAllGames();
            Console.WriteLine(gamList.Count);

            #endregion

            #region WordFam Tests

            // select all
            Service wfaServ = new Service();
            WordFamList wfaList = await wfaServ.SelectAllWordFams();
            foreach (var wfa in wfaList)
            {
                await Console.Out.WriteLineAsync($"{wfa.Desc}");
            }
            Console.WriteLine(wfaList.Count);

            // insert
            WordFam testWfa = new WordFam() { Desc = "Test" };
            await wfaServ.InsertAWordFam(testWfa);

            wfaList = await wfaServ.SelectAllWordFams();
            foreach (var wfa in wfaList)
            {
                await Console.Out.WriteLineAsync($"{wfa.Desc}");
            }
            Console.WriteLine(wfaList.Count);

            // update
            WordFam updWfa = wfaList.Last();
            updWfa.Desc = "UpdatedTest";
            await wfaServ.UpdateAWordFam(updWfa);

            wfaList = await wfaServ.SelectAllWordFams();
            foreach (var wfa in wfaList)
            {
                await Console.Out.WriteLineAsync($"{wfa.Desc}");
            }
            Console.WriteLine(wfaList.Count);

            // delete
            int wfaId = wfaList.Last().Id;
            await wfaServ.DeleteAWordFam(wfaId);

            wfaList = await wfaServ.SelectAllWordFams();
            Console.WriteLine(wfaList.Count);

            #endregion

            #region Lesson Tests

            // select all
            Service lesServ = new Service();
            LessonList lesList = await lesServ.SelectAllLessons();
            foreach (var les in lesList)
            {
                await Console.Out.WriteLineAsync($"{les.WordFamId.Id}");
            }
            Console.WriteLine(lesList.Count);

            // insert
            Lesson testLes = new Lesson() { WordFamId = wfaList[0] };
            await lesServ.InsertALesson(testLes);

            lesList = await lesServ.SelectAllLessons();
            foreach (var les in lesList)
            {
                await Console.Out.WriteLineAsync($"{les.WordFamId.Id}");
            }
            Console.WriteLine(lesList.Count);

            // update
            Lesson updLes = lesList.Last();
            updLes.WordFamId.Id = 3;
            await lesServ.UpdateALesson(updLes);

            lesList = await lesServ.SelectAllLessons();
            foreach (var les in lesList)
            {
                await Console.Out.WriteLineAsync($"{les.WordFamId.Id}");
            }
            Console.WriteLine(lesList.Count);

            // delete
            int lesId = lesList.Last().Id;
            await lesServ.DeleteALesson(lesId);

            lesList = await lesServ.SelectAllLessons();
            Console.WriteLine(lesList.Count);

            #endregion

            #region GameForLesson Tests

            // select all
            Service gflServ = new Service();
            GameForLessonList gflList = await gflServ.SelectAllGameForLessons();
            foreach (var gfl in gflList)
            {
                await Console.Out.WriteLineAsync($"{gfl.GameId.Desc}");
            }
            Console.WriteLine(gflList.Count);

            // insert
            GameForLesson testGfl = new GameForLesson() { GameId = gamList[0], LessonId = lesList[0] };
            await gflServ.InsertAGameForLesson(testGfl);

            gflList = await gflServ.SelectAllGameForLessons();
            foreach (var gfl in gflList)
            {
                await Console.Out.WriteLineAsync($"{gfl.GameId.Desc}");
            }
            Console.WriteLine(gflList.Count);

            // update
            GameForLesson updGfl = gflList.Last();
            updGfl.GameId.Id = 2;
            await gflServ.UpdateAGameForLesson(updGfl);

            gflList = await gflServ.SelectAllGameForLessons();
            foreach (var gfl in gflList)
            {
                await Console.Out.WriteLineAsync($"{gfl.GameId.Desc}");
            }
            Console.WriteLine(gflList.Count);

            // delete
            int gflId = gflList.Last().Id;
            await gflServ.DeleteAGameForLesson(gflId);

            gflList = await gflServ.SelectAllGameForLessons();
            Console.WriteLine(gflList.Count);

            #endregion

            #region Points Tests

            // select all
            Service pntServ = new Service();
            PointsList pntList = await pntServ.SelectAllPoints();
            foreach (var pnt in pntList)
            {
                await Console.Out.WriteLineAsync($"{pnt.UserId.Id}");
            }
            Console.WriteLine(pntList.Count);

            // insert
            Points testPnt = new Points() { GameId = gamList[0], UserId = usrList[1] };
            await pntServ.InsertAPoints(testPnt);

            pntList = await pntServ.SelectAllPoints();
            foreach (var pnt in pntList)
            {
                await Console.Out.WriteLineAsync($"{pnt.UserId.Id}");
            }
            Console.WriteLine(pntList.Count);

            // update
            Points updPnt = pntList.Last();
            updPnt.GameId.Id = 2;
            await pntServ.UpdateAPoints(updPnt);

            pntList = await pntServ.SelectAllPoints();
            foreach (var pnt in pntList)
            {
                await Console.Out.WriteLineAsync($"{pnt.UserId.Id}");
            }
            Console.WriteLine(pntList.Count);

            // delete
            int pntId = pntList.Last().Id;
            await pntServ.DeleteAPoints(pntId);

            pntList = await pntServ.SelectAllPoints();
            Console.WriteLine(pntList.Count);

            #endregion

            #region UserStatus Tests

            // select all
            Service ustServ = new Service();
            UserStatusList ustList = await ustServ.SelectAllUserStatuses();
            foreach (var ust in ustList)
            {
                await Console.Out.WriteLineAsync($"{ust.LastStep}");
            }
            Console.WriteLine(ustList.Count);

            // insert
            UserStatus testUst = new UserStatus() { LastAccessDate = new DateTime(2008, 03, 03), UserId = usrList[1], LastStep = 2, LessonId = lesList[0], Progress = 50 };
            await ustServ.InsertAUserStatus(testUst);

            ustList = await ustServ.SelectAllUserStatuses();
            foreach (var ust in ustList)
            {
                await Console.Out.WriteLineAsync($"{ust.LastStep}");
            }
            Console.WriteLine(ustList.Count);

            // update
            UserStatus updUst = ustList.Last();
            updUst.LastStep = 1000;
            await ustServ.UpdateAUserStatus(updUst);

            ustList = await ustServ.SelectAllUserStatuses();
            foreach (var ust in ustList)
            {
                await Console.Out.WriteLineAsync($"{ust.LastStep}");
            }
            Console.WriteLine(ustList.Count);

            //delete
            int ustId = ustList.Last().Id;
            await ustServ.DeleteAUserStatus(ustId);

            ustList = await ustServ.SelectAllUserStatuses();
            Console.WriteLine(ustList.Count);

            #endregion

            #region Word Tests

            // select all
            Service worServ = new Service();
            WordList worList = await worServ.SelectAllWords();
            foreach (var wor in worList)
            {
                await Console.Out.WriteLineAsync($"{wor.EnglishTrl}");
            }
            Console.WriteLine(worList.Count);

            // insert
            Word testWor = new Word() { DifficultyId = difList[0], EnglishTrl = "Test", WordFamId = wfaList[0], WordTxt = "בדיקה", WordType = "Noun" };
            await worServ.InsertAWord(testWor);

            worList = await worServ.SelectAllWords();
            foreach (var wor in worList)
            {
                await Console.Out.WriteLineAsync($"{wor.EnglishTrl}");
            }
            Console.WriteLine(worList.Count);

            // update
            Word updWor = worList.Last();
            updWor.EnglishTrl = "UpdatedTest";
            await worServ.UpdateAWord(updWor);

            worList = await worServ.SelectAllWords();
            foreach (var wor in worList)
            {
                await Console.Out.WriteLineAsync($"{wor.EnglishTrl}");
            }
            Console.WriteLine(worList.Count);

            // delete
            int worId = worList.Last().Id;
            await worServ.DeleteAWord(worId);

            worList = await worServ.SelectAllWords();
            Console.WriteLine(worList.Count);

            #endregion

            #region WordComp Tests

            // select all
            Service wcoServ = new Service();
            WordCompList wcoList = await wcoServ.SelectAllWordComps();
            foreach (var wco in wcoList)
            {
                await Console.Out.WriteLineAsync($"{wco.WordId.Id}");
            }
            Console.WriteLine(wcoList.Count);

            // insert
            WordComp testWco = new WordComp() { UserId = usrList[1], WordId = worList[0] };
            await wcoServ.InsertAWordComp(testWco);

            wcoList = await wcoServ.SelectAllWordComps();
            foreach (var wco in wcoList)
            {
                await Console.Out.WriteLineAsync($"{wco.WordId.Id}");
            }
            Console.WriteLine(wcoList.Count);

            // update
            WordComp updWco = wcoList.Last();
            updWco.WordId.Id = 10;
            await wcoServ.UpdateAWordComp(updWco);

            wcoList = await wcoServ.SelectAllWordComps();
            foreach (var wco in wcoList)
            {
                await Console.Out.WriteLineAsync($"{wco.WordId.Id}");
            }
            Console.WriteLine(wcoList.Count);

            // delete
            int wcoId = wcoList.Last().Id;
            await wcoServ.DeleteAWordComp(wcoId);

            wcoList = await wcoServ.SelectAllWordComps();
            Console.WriteLine(wcoList.Count);

            #endregion



        }
    }
}
