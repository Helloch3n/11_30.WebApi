using _11_30.Domain.Entities.QuestionBank;
using _11_30.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace _11_30.Infrastructure.Repositories
{
    public class QuestionBankRepository : IQuestionBankRepository
    {
        private readonly AppDbContext _appDbContext;

        public QuestionBankRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<List<QuestionBank>> GetAllAsync()
        {
            List<QuestionBank> dbQuestionBanks = await _appDbContext.QuestionBanks.ToListAsync();
            return dbQuestionBanks;
        }

        public async Task<Question> GetQuestionByIdAsync(Guid id)
        {
            var dbQuestion = await _appDbContext.Questions.Include(o => o.QuestionType).FirstOrDefaultAsync(o => o.Id == id);
            return dbQuestion;
        }

        public async Task<Question> GetQuestionByTitleAsync(string title, Guid questionBankId)
        {
            //title = title.Replace('（', '%');
            //title = title.Replace('）', '%');
            //title = title.Replace('(', '%');
            //title = title.Replace(')', '%');
            //title = title.Replace(' ', '%');
            //title = title.Replace('_', '%');
            //title = title.Replace(',', '%');
            //title = title.Replace('.', '%');
            //title = title.Replace('!', '%');
            //title = title.Replace('?', '%');
            //title = title.Replace('，', '%');
            //title = title.Replace('。', '%');
            //title = title.Replace('！', '%');
            //title = title.Replace('？', '%');
            //title = title.Replace('\'', '%');
            //title = title.Replace('‘', '%');
            //title = title.Replace('’', '%');
            // 正则匹配非汉字、非英文、非数字的字符
            string pattern = @"[^\u4e00-\u9fa5a-zA-Z0-9]";
            title = Regex.Replace(title, pattern, "%");
            Question dbQuestion = await _appDbContext.Questions.Where(o => EF.Functions.Like(o.Title, $"%{title}%") && o.QuestionBankId == questionBankId).FirstOrDefaultAsync();
            if (dbQuestion == null)
            {
                throw new Exception($"未找到题目：{title}，题库ID：{questionBankId}，请检查题库或题目是否存在");
            }
            return dbQuestion;
        }

        public async Task<QuestionBank> GetByIdAsync(Guid id)
        {
            var dbQuestionBank = await _appDbContext.QuestionBanks.Where(o => o.Id == id).FirstOrDefaultAsync();
            return dbQuestionBank;
        }

        public async Task Add(QuestionBank questionBank)
        {
            await _appDbContext.AddAsync(questionBank);
        }
    }
}
