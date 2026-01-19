using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Survey;
using Survey2_res.Views;

namespace Survey2_res.Lib
{
    public class Factory
    {
        Repository repo = new Repository(new Survey2());
        public void RegisterTest(Test test)
        {
            repo.InsertEntity<Test>(test);
        }
        public List<TestView> GetAllTests()
        {
            List<Test> tests = repo.GetEntities<Test>();
            return MapTestToTestView(tests);

            
        }
        private List<TestView> MapTestToTestView(List<Test> tests)
        {
            return tests.Select(t => new TestView
            {
                Id_Test = t.Id_Test,
                Name = t.Name,
                Duration = t.Duration,
                Author = t.Author,
                CreateDate = t.CreateDate,
                IsActive = t.IsActive
            }).ToList();
        }
        public List<Question> GetTestQuestions(long testId)
        {
            return repo.GetEntitiesByFilter<Question>(q => q.Id_Test == testId);
        }
        public bool DeleteTest(long testId)
        {
            return repo.DeleteEntity<Test>(testId);
        }
        public bool UpdateTest(Test test)
        {
            return repo.UpdateEntity<Test>(test);
        }
        public Test GetTestById(long testId)
        {
            return repo.GetEntityById<Test>(testId);
        }
        public bool DeleteQuestion(long questionId)
        {
            try
            {

                return repo.DeleteEntity<Question>(questionId);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public void RegisterQuestion(Question question)
        {
            repo.InsertEntity<Question>(question);
        }
        public bool UpdateQuestion(Question question)
        {
            Question existingQuestion = repo.GetEntityById<Question>(question.Id_Question);
            if (existingQuestion != null)
            {
                existingQuestion.Question1 = question.Question1;
                existingQuestion.Answer1 = question.Answer1;
                existingQuestion.Answer2 = question.Answer2;
                existingQuestion.Answer3 = question.Answer3;
                existingQuestion.Answer4 = question.Answer4;
                existingQuestion.CorrectNr = question.CorrectNr;
                return repo.UpdateEntity<Question>(existingQuestion);
            }
            return false;
        }
    }

}
