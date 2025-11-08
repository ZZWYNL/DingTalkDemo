using DingTalkDemo.Helper;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using DingTalkDemo.Models;

namespace DingTalkDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DingTalkDemoController : ControllerBase
    {
        private readonly DingTalkClient _dingTalkClient;
        public DingTalkDemoController(DingTalkClient dingTalkClient)
        {
            _dingTalkClient = dingTalkClient;
        }
        /// <summary>
        /// 获取部门所有用户
        /// </summary>
        /// <param name="dept_id">部门id</param>
        /// <param name="cursor">分页参数</param>
        /// <param name="size">分页大小</param>
        /// <returns></returns>
        [HttpPost("getAllUsers")]
        public async Task<IActionResult> GetAllUsers(int dept_id, int cursor, int size)
        {
          var result= await _dingTalkClient.GetMembersAsync(dept_id, cursor, size);
           return Ok(result);
        }
        /// <summary>
        /// 获取单个用户信息
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpPost("getSingleUser")]
        public async Task<IActionResult> GetSingleUser(string userid)
        {
            var result = await _dingTalkClient.GetMemberAsync(userid);
            return Ok(result);
        }
        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="memberInfo"></param>
        /// <returns></returns>
        [HttpPost("createUser")]
        public async Task<IActionResult> CreateUser(MemberInfomation memberInfo)
        {
            await _dingTalkClient.CreateMemberAsync(memberInfo);
            return Ok("邀请成功！请等待对方确认同意！");
        }
        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="memberInfo"></param>
        /// <returns></returns>
        [HttpPost("updateUser")]
        public async Task<IActionResult> UpdateUser(MemberInfomation memberInfo)
        {
            await _dingTalkClient.UpdateMemberAsync(memberInfo);
            return Ok("用户信息更新成功");
        }
        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpPost("deleteUser")]
        public async Task<IActionResult> DeleteUser(string userid)
        {
            await _dingTalkClient.DeleteMemberAsync(userid);
            return Ok("用户已删除！");
        }
        /// <summary>
        /// 发送文本消息
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        [HttpPost("sendTextMessage")]
        public async Task<IActionResult> SendTextMessage(string userid,string content)
        {
            await _dingTalkClient.SendTextMessageAsync(userid, content);
            return Ok();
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
        [HttpPost("sendCardMessage")]
        public async Task<IActionResult> SendCardMessage(string userid, string title, string text, string btnText, string btnUrl,string markdown)
        {
            await _dingTalkClient.SendCardMessageAsync(userid, title, text, btnText, btnUrl, markdown);
            return Ok();
        }
    }
}
