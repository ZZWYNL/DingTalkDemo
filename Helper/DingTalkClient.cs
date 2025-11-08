using DingTalkDemo.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Configuration.Json;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace DingTalkDemo.Helper
{
    public class DingTalkClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _apiKeySecret;
        private readonly string _apiBaseUrl;
        private readonly string _apiAgentId;
        private string _acceesToken;
        private DateTime _tokenExpriryTime;
        public DingTalkClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["DingTalk:AppKey"]!;
            _apiKeySecret = configuration["DingTalk:AppSecret"]!;
            _apiBaseUrl = configuration["DingTalk:ApiBaseUrl"]!;
            _apiAgentId = configuration["DingTalk:AgentId"]!;
        }
        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> GetAcceesTokenAsync()
        {
            //有token直接返回
            if (!string.IsNullOrEmpty(_acceesToken) && DateTime.Now < _tokenExpriryTime)
            {
                return _acceesToken;
            }
            //没有再调用
            var url = $"{_apiBaseUrl}gettoken?appkey={_apiKey}&appsecret={_apiKeySecret}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var tokenData = JsonSerializer.Deserialize<TokenResponse>(result)!;
            if (tokenData.Errcode != 0)
            {
                throw new Exception($"获取AccessToken失败：{tokenData.Errmsg}");
            }
            _acceesToken = tokenData.AccessToken;
            _tokenExpriryTime = DateTime.Now.AddSeconds(tokenData.ExpiresIn - 600);
            return _acceesToken;
        }

        /// <summary>
        /// 获取部门所有用户
        /// </summary>
        /// <param name="dept_id"></param>
        /// <param name="cursor"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<Member>> GetMembersAsync(int dept_id , int cursor , int size)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}topapi/v2/user/list?access_token={token}&dept_id={dept_id}&cursor={cursor}&size={size}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var memberList = JsonSerializer.Deserialize<MemberListResponse>(result)!;
            if (memberList.Errcode != 0)
            {
                throw new Exception($"查询成员失败：{memberList.Errmsg}");
            }
            return memberList.Result.Userlist;
        }
        /// <summary>
        /// 获取单个用户  
        /// </summary>
        /// <param name="userid">用户userid</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MemberInfomation> GetMemberAsync(string userid)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}topapi/v2/user/get?access_token={token}&userid={userid}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var memberList = JsonSerializer.Deserialize<MemberInfomation>(result)!;
            if (memberList.Errcode != 0)
            {
                throw new Exception($"查询成员失败：{memberList.Errmsg}");
            }
            return memberList;
        }
        /// <summary>
        /// 添加部门用户
        /// </summary>
        /// <param name="memberinfo">用户对象信息</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task CreateMemberAsync(MemberInfomation memberinfo)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}topapi/v2/user/create?access_token={token}";
            var json = JsonSerializer.Serialize(new
            {
                userid=memberinfo.UserId,
                name=memberinfo.Name,
                mobile=memberinfo.Mobile,
                dept_id_list=memberinfo.Department,
                title=memberinfo.Position
            });
            var content=new StringContent(json,System.Text.Encoding.UTF8,"application/json");
            var response = await _httpClient.PostAsync(url,content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var memberList = JsonSerializer.Deserialize<ApiResponse>(result)!;
            if (memberList.Errcode != 0&&memberList.Errcode!=40103)
            {
                throw new Exception($"创建成员失败：{memberList.Errmsg}");
            }
        }
        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="memberinfo"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task UpdateMemberAsync(MemberInfomation memberinfo)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}topapi/v2/user/update?access_token={token}";
            var json = JsonSerializer.Serialize(new
            {
                userid = memberinfo.UserId,
                name = memberinfo.Name,
                mobile = memberinfo.Mobile,
                dept_id_list = memberinfo.Department,
                title = memberinfo.Position
            });
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var memberList = JsonSerializer.Deserialize<ApiResponse>(result)!;
            if (memberList.Errcode != 0)
            {
                throw new Exception($"更新成员信息失败：{memberList.Errmsg}");
            }
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task DeleteMemberAsync(string userid)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}topapi/v2/user/delete?access_token={token}&userid={userid}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            var memberList = JsonSerializer.Deserialize<ApiResponse>(result)!;
            if (memberList.Errcode != 0)
            {
                throw new Exception($"删除失败：{memberList.Errmsg}");
            }
        }
        /// <summary>
        /// 发送文本消息，可以指定用户（多个）
        /// </summary>
        /// <param name="userid">用户</param>
        /// <param name="content">文本消息</param>
        /// <returns></returns>
        public async Task<SendMessageResult> SendTextMessageAsync(string userid,string content)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}/topapi/message/corpconversation/asyncsend_v2?access_token={token}";
            var messageBody = new
            {
                agent_id = long.Parse(_apiAgentId),
                userid_list = userid,
                msg = new
                {
                    msgtype = "text",
                    text = new { content = content }
                }
            };
            var json= JsonSerializer.Serialize(messageBody);
            var sendContent =new StringContent(json,Encoding.UTF8,"application/json");
            var response = await _httpClient.PostAsync(url,sendContent);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SendMessageResult>(result)!;
        }
        /// <summary>
        /// 发送卡片消息
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="title"></param>
        /// <param name="text"></param>
        /// <param name="btnText"></param>
        /// <param name="btnUrl"></param>
        /// <param name="markdown"></param>
        /// <returns></returns>
        public async Task<SendMessageResult> SendCardMessageAsync(string userid, string title,string text,string btnText,string btnUrl,string markdown)
        {
            var token = await GetAcceesTokenAsync();
            var url = $"{_apiBaseUrl}/topapi/message/corpconversation/asyncsend_v2?access_token={token}";
            var messageBody = new
            {
                agent_id = long.Parse(_apiAgentId),
                userid_list = userid,
                msg = new
                {
                    msgtype = "action_card",
                    action_card = new
                    {
                        title = title,
                        text = text,
                        single_title = btnText,
                        single_url = btnUrl,
                        markdown= markdown
                    }
                }
            };
            var json = JsonSerializer.Serialize(messageBody);
            var sendContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, sendContent);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<SendMessageResult>(result)!;
        }

    }
}